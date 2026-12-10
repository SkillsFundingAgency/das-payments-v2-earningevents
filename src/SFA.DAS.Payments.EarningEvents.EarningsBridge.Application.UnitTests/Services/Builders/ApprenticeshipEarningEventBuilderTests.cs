using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Moq;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;
using SFA.DAS.Payments.EarningEvents.Messages.Events;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;


namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.UnitTests.Services.Builders;


[TestFixture]
public class ApprenticeshipEarningEventBuilderTests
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
                LearningType = Messages.External.LearningType.Apprenticeship,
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
                                        EarningType = Messages.External.EarningType.Learning,
                                        LearningId = 123456
                                    }
                                }
                            }
                        }
                    }
                }
        };

        mocker.GetMock<IGSLApprenticeshipsMapper>()
            .Setup(x => x.Map(It.IsAny<CalculateGrowthAndSkillsPayments>(), It.IsAny<short>(), It.IsAny<byte>(), It.IsAny<GSLApprenticeshipEarningsEvent>()));
    }

    [Test]
    public async Task Builds_GSLApprenticeship_Earning_Event()
    {
        var builder = mocker.CreateInstance<ApprenticeshipEarningEventBuilder>();
        var earningEvent = builder.Build(message, 2627, 1);
        earningEvent.Should().NotBeNull();
        earningEvent.Should().BeAssignableTo<ApprenticeshipEarningEventBuilder>();
    }
}
