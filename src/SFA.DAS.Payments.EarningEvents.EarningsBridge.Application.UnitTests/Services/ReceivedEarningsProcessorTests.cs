using Moq;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.EarningEvents.Model;


namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.UnitTests.Services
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

        [Test]
        public async Task Saves_Received_Earnings()
        {
            var processor = mocker.CreateInstance<ReceivedEarningsProcessor>();

            await processor.ProcessEarnings(message);

            mocker.GetMock<IEarningsRepository>()
                .Verify(r => r.SaveEarnings(It.Is<ReceivedEarning>(e => e.EarningsId == message.EarningsId)), Times.Once);
        }
    }
}
