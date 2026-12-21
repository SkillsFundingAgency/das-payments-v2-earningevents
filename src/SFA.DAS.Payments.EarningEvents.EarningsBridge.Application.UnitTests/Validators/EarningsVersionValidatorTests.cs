using FluentAssertions;
using Moq;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Validators;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.EarningEvents.Model;
using SFA.DAS.Payments.Model.Core.Entities;
using UUIDNext;
using UUIDNext.Tools;


namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.UnitTests.Validators;

[TestFixture]
public class EarningsVersionValidatorTests
{
    private Moq.AutoMock.AutoMocker mocker;
    private CalculateGrowthAndSkillsPayments message;

    [SetUp]
    public void Setup()
    {
        mocker = new Moq.AutoMock.AutoMocker();
        message = new CalculateGrowthAndSkillsPayments
        {
            EarningsId = Uuid.NewDatabaseFriendly(Database.SqlServer),
            EmployerContribution = 1000m,
            UKPRN = 1234567,
            Training = new Training
            {
                CourseType =    Messages.External.CourseType.Apprenticeship,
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
    public async Task IsLatest_Returns_True_If_No_Existing_Earnings() 
    {
        // Arrange
        var validator = mocker.CreateInstance<EarningsVersionValidator>();
        var earningId = Guid.NewGuid();
        mocker.GetMock<IEarningsRepository>()
            .Setup(r => r.GetReceivedEarningId(It.IsAny<long>(), It.IsAny<long>(), message.Training.CourseType.ToModelCourseType(), 
                It.IsAny<string>(), It.IsAny<Guid>()))
            .ReturnsAsync(Guid.Empty);

        // Act
        var result = await validator.IsLatest(message);

        // Assert
        result.Should().BeTrue();
    }

    [TestCase(Messages.External.CourseType.Apprenticeship)]
    [TestCase(Messages.External.CourseType.FunctionalSkill)]
    [TestCase(Messages.External.CourseType.ShortCourse)]
    public async Task IsLatest_Ensures_EarningId_Is_Later_Than_Existing_Earning_Id(Messages.External.CourseType courseType) 
    {
        // Arrange
        var validator = mocker.CreateInstance<EarningsVersionValidator>();
        var existingEarningsId = Uuid.NewDatabaseFriendly(Database.SqlServer);
        Thread.Sleep(100);
        message.EarningsId = Uuid.NewDatabaseFriendly(Database.SqlServer);
        message.Training.CourseType = courseType;
        mocker.GetMock<IEarningsRepository>()
            .Setup(r => r.GetReceivedEarningId(It.IsAny<long>(), It.IsAny<long>(), courseType.ToModelCourseType(), It.IsAny<string>(), It.IsAny<Guid>()))
            .ReturnsAsync(existingEarningsId);
        
        // Act
        var result = await validator.IsLatest(message);
        
        // Assert
        result.Should().BeTrue();
    }


    [Test]
    public async Task IsLatest_Rejects_EarningsId_If_Older_Than_Existing_Earning_Id()
    {
        var validator = mocker.CreateInstance<EarningsVersionValidator>();
        message.EarningsId = Uuid.NewDatabaseFriendly(Database.SqlServer);
        Thread.Sleep(100);
        var existingEarningsId = Uuid.NewDatabaseFriendly(Database.SqlServer);
//        message.Training.CourseType = courseType;
        mocker.GetMock<IEarningsRepository>()
            .Setup(r => r.GetReceivedEarningId(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<Model.CourseType>(), It.IsAny<string>(), It.IsAny<Guid>()))
            .ReturnsAsync(existingEarningsId);

        // Act
        var result = await validator.IsLatest(message);

        // Assert
        result.Should().BeFalse();
    }

    [Test]
    public async Task IsLatest_Rejects_EarningsId_If_Same_As_Existing_Earning_Id()
    {
        var validator = mocker.CreateInstance<EarningsVersionValidator>();
        var existingEarningsId = Uuid.NewDatabaseFriendly(Database.SqlServer);
        message.EarningsId = existingEarningsId;
        mocker.GetMock<IEarningsRepository>()
            .Setup(r => r.GetReceivedEarningId(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<Model.CourseType>(), It.IsAny<string>(), It.IsAny<Guid>()))
            .ReturnsAsync(existingEarningsId);

        // Act
        var result = await validator.IsLatest(message);

        // Assert
        result.Should().BeFalse();
    }
}
