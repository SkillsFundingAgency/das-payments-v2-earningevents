using Moq;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Handlers;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Validators;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.EarningEvents.Model;


namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.UnitTests.Processors
{

    [TestFixture]
    public class ReceivedEarningsProcessorTests 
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
            mocker.GetMock<IEarningsVersionValidator>()
                .Setup(v => v.IsLatest(message))
                .ReturnsAsync(true);
            mocker.GetMock<IReceivedEarningsMapper>()
                .Setup(m => m.Map(message))
                .Returns(new ReceivedEarning
                {
                    EarningsId = message.EarningsId,
                    UKPRN = message.UKPRN,
                    LearnerUln = message.Learner.ULN,
                    LearnerReference = message.Learner.Reference,
                    LearnerKey = message.Learner.LearnerKey,
                    CourseType = message.Training.CourseType.ToModelCourseType(),
                    LearningType = message.Training.LearningType.ToModelLearningType(),
                    LearningKey = message.Training.LearningKey,
                    CourseCode = message.Training.CourseCode,
                    CourseReference = message.Training.CourseReference,
                    StartDate = message.Training.StartDate,
                    EarningsDateTime = DateTime.UtcNow
                });
        }

        [Test]
        public async Task Validates_GSLCalculatePaymentsMessage()
        {
            var processor = mocker.CreateInstance<ReceivedEarningsProcessor>();

            await processor.ProcessEarnings(message);

            mocker.GetMock<ICalculateGSLPaymentsValidator>()
                .Verify(v => v.Validate(message), Times.Once);
        }

        [Test]
        public async Task Does_Not_Process_Received_Earnings_If_Validation_Fails()
        {
            // Arrange
            var processor = mocker.CreateInstance<ReceivedEarningsProcessor>();
            mocker.GetMock<ICalculateGSLPaymentsValidator>()
                .Setup(v => v.Validate(message))
                .Throws(new Exception("Validation failed"));
            // Act
            Assert.ThrowsAsync<Exception>(async () =>
                await processor.ProcessEarnings(message));
            // Assert
            mocker.GetMock<IEarningsProcessor>()
                .Verify(v => v.Process(message), Times.Never);
        }


        [Test]
        public async Task Does_Not_Save_Received_Earnings_If_Is_Not_Latest_Earnings_For_Training()
        {
            var processor = mocker.CreateInstance<ReceivedEarningsProcessor>();
            mocker.GetMock<IEarningsVersionValidator>()
                .Setup(v => v.IsLatest(message))
                .ReturnsAsync(false);

            await processor.ProcessEarnings(message);

            mocker.GetMock<IEarningsRepository>()
                .Verify(v => v.SaveEarnings(It.IsAny<ReceivedEarning>()), Times.Never);
        }


        [Test]
        public async Task Saves_Received_Earnings()
        {
            var processor = mocker.CreateInstance<ReceivedEarningsProcessor>();

            await processor.ProcessEarnings(message);

            mocker.GetMock<IEarningsRepository>()
                .Verify(r => r.SaveEarnings(It.Is<ReceivedEarning>(e => e.EarningsId == message.EarningsId)), Times.Once);
        }

        [Test]
        public async Task Uses_Processor_To_Process_Received_Earnings()
        {
            // Arrange
            var processor = mocker.CreateInstance<ReceivedEarningsProcessor>();
            // Act
            await processor.ProcessEarnings(message);

            mocker.GetMock<IEarningsProcessor>()
                .Verify(p => p.Process(message), Times.Once);
        }
    }
}
