using Moq;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;
using SFA.DAS.Payments.EarningEvents.Messages.Events;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.EarningEvents.Model;
using SFA.DAS.Payments.Messages.Common.Events;
using SFA.DAS.Payments.Model.Core.Entities;


namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.UnitTests.Processors
{
    [TestFixture]
    public class EarningsProcessorTests
    {
        private Moq.AutoMock.AutoMocker mocker;
        private CalculateGrowthAndSkillsPayments message;

        [SetUp]
        public void Setup()
        {
            mocker = new Moq.AutoMock.AutoMocker();
            message = new CalculateGrowthAndSkillsPayments
            {
                EarningsId = Guid.NewGuid(),
                EmployerContribution = 1000m,
                UKPRN = 1234567,
                Training = new Training
                {
                    CourseType = Messages.External.CourseType.Apprenticeship,
                    CourseCode = "1234",
                    CourseReference = "ZSC00123",
                    LearningType = Messages.External.LearningType.ApprenticeshipUnit,
                    StartDate = new DateTime(DateTime.Now.Year, 1, 1),
                    TrainingStatus = Messages.External.TrainingStatus.Continuing,
                    AgeAtStartOfTraining = 25,
                    PlannedEndDate = new DateTime(DateTime.Now.AddYears(1).Year, 1, 15),
                    ActualEndDate = null
                },
                Learner = new Learner
                {
                    ULN = 1234567890,
                    Reference = "LEARNREF001",
                    LearnerKey = Guid.NewGuid()
                },
                Earnings = new List<Earnings>
                {
                    new Earnings
                    {
                        AcademicYear = 2526,
                        PricePeriods = new List<PricePeriod>
                        {
                            new PricePeriod
                            {
                                StartDate = new DateTime(2026, 1, 1),
                                Price = 5000m,
                                EndDate = new DateTime(2026, 1, 31),
                                CompletionAmount = 1000m,
                                InstalmentAmount = 2000m,
                                NumberOfInstalments = 2,
                                Periods = new List<EarningPeriod>
                                {
                                    new EarningPeriod
                                    {
                                        Employer = new Employer
                                        {
                                            EmployerType = Messages.External.EmployerType.Levy,
                                            AccountId = 10000,
                                            FundingAccountId = 10000
                                        },
                                        Amount = 2000m,
                                        DeliveryPeriod = 1,
                                        EarningType = Messages.External.EarningType.Milestone1,
                                        LearningId = 123456
                                    }
                                }
                            }
                        }
                    }
                }
            };

            mocker.GetMock<ICollectionPeriodService>()
                .Setup(s => s.GetOpenCollectionPeriods())
                .ReturnsAsync(new List<CollectionPeriodModel>
                {
                    new CollectionPeriodModel { AcademicYear = 2627, Period = 1 }
                });
            var builder = mocker.GetMock<IEarningEventBuilder>();
            builder.Setup(x => x.Build(It.IsAny<CalculateGrowthAndSkillsPayments>(), It.IsAny<short>(), It.IsAny<byte>()))
                .Returns(() => mocker.GetMock<IEarningEvent>().Object);

            mocker.GetMock<IEarningEventBuilderFactory>()
                .Setup(x => x.Create(It.IsAny<Messages.External.CourseType>()))
                .Returns(() => builder.Object);          

        }

        [Test]
        public async Task Does_Not_Publish_Earnings_If_No_Open_Collection_Periods()
        {
            // Arrange
            var processor = mocker.CreateInstance<EarningsProcessor>();
            mocker.GetMock<ICollectionPeriodService>()
                .Setup(s => s.GetOpenCollectionPeriods())
                .ReturnsAsync(new List<CollectionPeriodModel>());

            // Act
            await processor.Process(message);

            mocker.GetMock<IPaymentsServiceBusPublisher>()
                .Verify(p => p.Publish<object>(It.IsAny<object>()), Times.Never);
        }

        [Test]
        public async Task Does_Not_Record_Processed_Period_If_No_Open_Collection_Periods()
        {
            // Arrange
            var processor = mocker.CreateInstance<EarningsProcessor>();
            mocker.GetMock<ICollectionPeriodService>()
                .Setup(s => s.GetOpenCollectionPeriods())
                .ReturnsAsync(new List<CollectionPeriodModel>());

            // Act
            await processor.Process(message);

            mocker.GetMock<IEarningsRepository>()
                .Verify(p => p.SaveProcessedOn(It.IsAny<Guid>(), It.IsAny<short>(), It.IsAny<byte>(), It.IsAny<Guid>(), It.IsAny<DateTime>()), Times.Never);
        }

        [Test]
        public async Task Does_Not_Use_External_Earnings_Id_For_EarningsEventId()
        {
            var processor = mocker.CreateInstance<EarningsProcessor>();

            await processor.Process(message);

            mocker.GetMock<IEarningsRepository>()
                .Verify(p => p.SaveProcessedOn(It.IsAny<Guid>(), It.IsAny<short>(), It.IsAny<byte>(),
                It.Is<Guid>(g => g != message.EarningsId), It.IsAny<DateTime>()), Times.Once);
        }

        [Test]
        public async Task Uses_EarningId_To_Save_ProcessedOn_Data()
        {
            // Arrange
            var processor = mocker.CreateInstance<EarningsProcessor>();
            mocker.GetMock<ICollectionPeriodService>()
                .Setup(s => s.GetOpenCollectionPeriods())
                .ReturnsAsync(new List<CollectionPeriodModel>
                {
                    new CollectionPeriodModel { AcademicYear = 2627, Period = 1 }
                });

            // Act
            await processor.Process(message);

            mocker.GetMock<IEarningsRepository>()
                .Verify(p => p.SaveProcessedOn(It.Is<Guid>(g => g == message.EarningsId), It.IsAny<short>(), It.IsAny<byte>(), It.IsAny<Guid>(), It.IsAny<DateTime>()), Times.Once);

        }

        [Test]
        public async Task Record_Processed_Period_For_Open_Collection_Period()
        {
            // Arrange
            var processor = mocker.CreateInstance<EarningsProcessor>();

            // Act
            await processor.Process(message);

            mocker.GetMock<IEarningsRepository>()
                .Verify(p => p.SaveProcessedOn(It.Is<Guid>(g => g == message.EarningsId), It.Is<short>(ay => ay == 2627), It.Is<byte>(p => p == 1), It.IsAny<Guid>(), It.IsAny<DateTime>()), Times.Once);

        }

        [TestCase(Messages.External.CourseType.Apprenticeship)]
        [TestCase(Messages.External.CourseType.FunctionalSkill)]
        [TestCase(Messages.External.CourseType.ShortCourse)]
        public async Task Uses_EventBuilderFactory_To_Get_Earning_Event_Builder(Messages.External.CourseType courseType)
        {
            var processor = mocker.CreateInstance<EarningsProcessor>();
            message.Training.CourseType = courseType;

            await processor.Process(message);

            mocker.GetMock<IEarningEventBuilderFactory>()
                .Verify(x => x.Create(It.Is<Messages.External.CourseType>(c => c == courseType)), Times.Once);
        }

        [Test]
        public async Task Uses_Builder_To_Build_The_Earning_Event() 
        {
            var processor = mocker.CreateInstance<EarningsProcessor>();
            mocker.GetMock<ICollectionPeriodService>()
                .Setup(s => s.GetOpenCollectionPeriods())
                .ReturnsAsync(new List<CollectionPeriodModel>
                {
                    new CollectionPeriodModel { AcademicYear = 2627, Period = 5 }
                });
            await processor.Process(message);

            mocker.GetMock<IEarningEventBuilder>()
                .Verify(x => x.Build(It.Is<CalculateGrowthAndSkillsPayments>(c => c == message),
                    It.Is<short>(ay => ay==2627),It.Is<byte>(p => p==5)), Times.Once);
        }

        [Test]
        public async Task Publishes_Earning_Event()
        {
            var processor = mocker.CreateInstance<EarningsProcessor>();
            await processor.Process(message);

            mocker.GetMock<IPaymentsServiceBusPublisher>()
                .Verify(p => p.Publish(It.IsAny<IEarningEvent>()), Times.Once);                
        }

        [Test]
        public async Task Publishes_Earning_Event_For_All_Open_Periods()
        {
            var processor = mocker.CreateInstance<EarningsProcessor>();
            mocker.GetMock<ICollectionPeriodService>()
                .Setup(s => s.GetOpenCollectionPeriods())
                .ReturnsAsync(new List<CollectionPeriodModel>
                {
                    new CollectionPeriodModel { AcademicYear = 2627, Period = 1 },
                    new CollectionPeriodModel { AcademicYear = 2526, Period = 13 }
                });
            await processor.Process(message);

            mocker.GetMock<IPaymentsServiceBusPublisher>()
                .Verify(p => p.Publish(It.IsAny<IEarningEvent>()), Times.Exactly(2));
        }

        [Test]
        public async Task Publishes_Associated_DAS_Earning_Received_Event()
        {
            mocker.GetMock<ICollectionPeriodService>()
                .Setup(s => s.GetOpenCollectionPeriods())
                .ReturnsAsync(new List<CollectionPeriodModel>
                {
                    new CollectionPeriodModel { AcademicYear = 2728, Period = 6 },
                });
            var processor = mocker.CreateInstance<EarningsProcessor>();
            await processor.Process(message);
            mocker.GetMock<IPaymentsServiceBusPublisher>()
                .Verify(p => p.Publish(It.Is<DasEarningsReceivedEvent>(ev => ev.CollectionPeriod.AcademicYear == 2728 && 
                    ev.CollectionPeriod.Period == 6 && ev.CourseCode == message.Training.CourseCode && 
                    ev.UKPRN == message.UKPRN && ev.ULN == message.Learner.ULN && 
                    ev.EarningsId == message.EarningsId && ev.LearningAimReference == message.Training.CourseReference)), 
                    Times.Once);
        }

        [Test]
        public async Task Record_Processed_Period_For_All_Open_Collection_Periods()
        {
            // Arrange
            var processor = mocker.CreateInstance<EarningsProcessor>();
            mocker.GetMock<ICollectionPeriodService>()
                .Setup(s => s.GetOpenCollectionPeriods())
                .ReturnsAsync(new List<CollectionPeriodModel>
                {
                    new CollectionPeriodModel { AcademicYear = 2627, Period = 1 },
                    new CollectionPeriodModel { AcademicYear = 2526, Period = 13 }
                });

            // Act
            await processor.Process(message);

            mocker.GetMock<IEarningsRepository>()
                .Verify(p => p.SaveProcessedOn(It.IsAny<Guid>(), It.Is<short>(ay => ay == 2526), It.Is<byte>(p => p == 13), It.IsAny<Guid>(), It.IsAny<DateTime>()), Times.Once);
            mocker.GetMock<IEarningsRepository>()
                .Verify(p => p.SaveProcessedOn(It.IsAny<Guid>(), It.Is<short>(ay => ay == 2627), It.Is<byte>(p => p == 1), It.IsAny<Guid>(), It.IsAny<DateTime>()), Times.Once);

        }
    }
}
