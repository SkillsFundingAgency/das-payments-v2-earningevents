using Moq;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.EarningEvents.Model;
using SFA.DAS.Payments.Model.Core.Entities;


namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.UnitTests.Processors;

[TestFixture]
public class ExistingEarningsProcessorTests
{
    private Moq.AutoMock.AutoMocker mocker;

    [SetUp]
    public void Setup()
    {
        mocker = new Moq.AutoMock.AutoMocker();
        mocker.GetMock<ICollectionPeriodService>()
            .Setup(x => x.GetOpenCollectionPeriods())
            .ReturnsAsync(() => new List<CollectionPeriodModel>
            {
                new CollectionPeriodModel { AcademicYear = 2627, Period = 3 }
            });
        mocker.GetMock<IEarningsRepository>()
            .Setup(x => x.GetUnProcessedProviders(It.IsAny<short>(), It.IsAny<byte>()))
            .ReturnsAsync(() => new List<long>
            {
                1111111111
            });
        var earningsId = Guid.NewGuid();
        var learnerKey = Guid.NewGuid();
        mocker.GetMock<IEarningsRepository>()
            .Setup(x => x.GetUnProcessedEarningsForProvider(It.IsAny<long>(), It.IsAny<short>(), It.IsAny<byte>()))
            .ReturnsAsync(() => new List<ReceivedEarning> { 
                new ReceivedEarning { Id = 1, EarningsId = earningsId, UKPRN = 1111111111, LearnerUln = 123456, LearnerKey = learnerKey, CourseType = Model.CourseType.Apprenticeship, CourseCode = "123", LearningType = Model.LearningType.Apprenticeship } 
            });

        mocker.GetMock<IReceivedEarningsMapper>()
            .Setup(m => m.Map(It.IsAny<ReceivedEarning>()))
            .Returns(() => CreateMessage());
    }

    [Test]
    public async Task Does_Not_Process_Earnings_If_No_Open_Periods() 
    {
        mocker.GetMock<ICollectionPeriodService>()
            .Setup(x => x.GetOpenCollectionPeriods())
            .ReturnsAsync(() => new List<CollectionPeriodModel>());

        var processor = mocker.CreateInstance<ExistingEarningsProcessor>();

        await processor.Process();

        mocker.GetMock<IEarningsProcessor>()
            .Verify(x => x.Process(It.IsAny<CalculateGrowthAndSkillsPayments>()), Times.Never());
    }

    [Test]
    public async Task Does_Not_Process_Providers_If_No_Existing_Earnings()
    {
        mocker.GetMock<IEarningsRepository>()
            .Setup(x => x.GetUnProcessedProviders(It.IsAny<short>(), It.IsAny<byte>()))
            .ReturnsAsync(() => new List<long>());

        var processor = mocker.CreateInstance<ExistingEarningsProcessor>();

        await processor.Process();

        mocker.GetMock<IEarningsProcessor>()
            .Verify(x => x.Process(It.IsAny<CalculateGrowthAndSkillsPayments>()), Times.Never());
    }

    [Test]
    public async Task Does_Not_Process_Provider_If_No_Existing_Earnings_For_Provider()
    {

        mocker.GetMock<IEarningsRepository>()
            .Setup(x => x.GetUnProcessedEarningsForProvider(It.IsAny<long>(), It.IsAny<short>(), It.IsAny<byte>()))
            .ReturnsAsync(() => new List<ReceivedEarning> {
                new ReceivedEarning { Id = 1, EarningsId = Guid.NewGuid(), CourseType = Model.CourseType.Apprenticeship, CourseCode = "123", LearningType = Model.LearningType.Apprenticeship }
            });

        var processor = mocker.CreateInstance<ExistingEarningsProcessor>();

        await processor.Process();

        mocker.GetMock<IEarningsProcessor>()
            .Verify(x => x.Process(It.IsAny<CalculateGrowthAndSkillsPayments>()), Times.Never());
    }

    [Test]
    public async Task Processes_Existing_Earnings_For_Providers()
    {        
        var processor = mocker.CreateInstance<ExistingEarningsProcessor>();

        await processor.Process();

        mocker.GetMock<IEarningsProcessor>()
            .Verify(x => x.Process(It.IsAny<CalculateGrowthAndSkillsPayments>(), It.Is<short>(ay => ay == 2627), It.Is<byte>(p => p==3)            ), Times.Once());
    }


    [Test]
    public async Task Processes_Existing_Earnings_At_Roll_Over()
    {
        mocker.GetMock<ICollectionPeriodService>()
            .Setup(x => x.GetOpenCollectionPeriods())
            .ReturnsAsync(() => new List<CollectionPeriodModel>
            {
                new CollectionPeriodModel { AcademicYear = 2627, Period = 13 },
                new CollectionPeriodModel { AcademicYear = 2728, Period = 1 }

            });

        mocker.GetMock<IEarningsRepository>()
            .Setup(x => x.GetUnProcessedEarningsForProvider(It.IsAny<long>(), It.Is<short>(ay => ay == 2627), It.Is<byte>(p => p == 13)))
            .ReturnsAsync(() => new List<ReceivedEarning> {
                new ReceivedEarning { Id = 1, EarningsId = Guid.NewGuid(), UKPRN = 1111111111, LearnerUln = 123456, LearnerKey = Guid.NewGuid(), CourseType = Model.CourseType.Apprenticeship, CourseCode = "123", LearningType = Model.LearningType.Apprenticeship },
                new ReceivedEarning { Id = 2, EarningsId = Guid.NewGuid(), UKPRN = 1111111111, LearnerUln = 123456, LearnerKey = Guid.NewGuid(), CourseType = Model.CourseType.Apprenticeship, CourseCode = "123", LearningType = Model.LearningType.Apprenticeship }
            });

        mocker.GetMock<IEarningsRepository>()
            .Setup(x => x.GetUnProcessedEarningsForProvider(It.IsAny<long>(), It.Is<short>(ay => ay == 2728), It.Is<byte>(p => p == 1)))
            .ReturnsAsync(() => new List<ReceivedEarning> {
                new ReceivedEarning { Id = 3, EarningsId = Guid.NewGuid(), UKPRN = 1111111111, LearnerUln = 123456, LearnerKey = Guid.NewGuid(), CourseType = Model.CourseType.Apprenticeship, CourseCode = "123", LearningType = Model.LearningType.Apprenticeship },
                new ReceivedEarning { Id = 4, EarningsId = Guid.NewGuid(), UKPRN = 1111111111, LearnerUln = 123456, LearnerKey = Guid.NewGuid(), CourseType = Model.CourseType.Apprenticeship, CourseCode = "123", LearningType = Model.LearningType.Apprenticeship },
                new ReceivedEarning { Id = 5, EarningsId = Guid.NewGuid(), UKPRN = 1111111111, LearnerUln = 123456, LearnerKey = Guid.NewGuid(), CourseType = Model.CourseType.Apprenticeship, CourseCode = "123", LearningType = Model.LearningType.Apprenticeship },
                new ReceivedEarning { Id = 6, EarningsId = Guid.NewGuid(), UKPRN = 1111111111, LearnerUln = 123456, LearnerKey = Guid.NewGuid(), CourseType = Model.CourseType.Apprenticeship, CourseCode = "123", LearningType = Model.LearningType.Apprenticeship }
            });

        var processor = mocker.CreateInstance<ExistingEarningsProcessor>();

        await processor.Process();

        mocker.GetMock<IEarningsProcessor>()
            .Verify(x => x.Process(It.IsAny<CalculateGrowthAndSkillsPayments>(), It.Is<short>(ay => ay == 2627), It.Is<byte>(p => p == 13)), Times.Exactly(2));
        mocker.GetMock<IEarningsProcessor>()
            .Verify(x => x.Process(It.IsAny<CalculateGrowthAndSkillsPayments>(), It.Is<short>(ay => ay == 2728), It.Is<byte>(p => p == 1)), Times.Exactly(4));
    }

    private CalculateGrowthAndSkillsPayments CreateMessage()
    {
        return new CalculateGrowthAndSkillsPayments
        {
            EarningsId = Guid.NewGuid(),
            EmployerContribution = 1000m,
            UKPRN = 1111111111,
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
    }

}
