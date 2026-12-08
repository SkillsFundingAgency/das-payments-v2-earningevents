using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Moq;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Handlers;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Validators;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using UUIDNext;


namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.UnitTests.Handlers
{
    [TestFixture]
    public class GSLCalculatePaymentsHandlerTests
    {
        private Moq.AutoMock.AutoMocker mocker;
        private CalculateGrowthAndSkillsPayments message;

        [SetUp]
        public void Setup()
        {
            mocker = new Moq.AutoMock.AutoMocker();
            mocker.GetMock<IEarningsVersionValidator>()
                .Setup(v => v.IsLatest(It.IsAny<CalculateGrowthAndSkillsPayments>()))
                .ReturnsAsync(true);
            message = new CalculateGrowthAndSkillsPayments
            {
                EarningsId = Uuid.NewDatabaseFriendly(Database.SqlServer),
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

        //[Test]
        //public async Task Validates_GSLCalculatePaymentsMessage()
        //{
        //    var handler = mocker.CreateInstance<GSLCalculatePaymentsHandler>();

        //    await handler.HandleGslCalculatePaymentsMessage(message);

        //    mocker.GetMock<ICalculateGSLPaymentsValidator>()
        //        .Verify(v => v.Validate(message), Times.Once);
        //}

        //[Test]
        //public async Task Does_Not_Process_Received_Earnings_If_Validation_Fails()
        //{
        //    // Arrange
        //    var handler = mocker.CreateInstance<GSLCalculatePaymentsHandler>();
        //    mocker.GetMock<ICalculateGSLPaymentsValidator>()
        //        .Setup(v => v.Validate(message))
        //        .Throws(new Exception("Validation failed"));
        //    // Act
        //    Assert.ThrowsAsync<Exception>(async () =>
        //        await handler.HandleGslCalculatePaymentsMessage(message));
        //    // Assert
        //    mocker.GetMock<INewReceivedEarningsProcessor>()
        //        .Verify(v => v.ProcessEarnings(message), Times.Never);
        //}


        //[Test]
        //public async Task Ensure_Message_Contains_Latest_Version_Of_Earnings_For_Training()
        //{
        //    // Arrange
        //    var handler = mocker.CreateInstance<GSLCalculatePaymentsHandler>();
        //    // Act
        //    await handler.HandleGslCalculatePaymentsMessage(message);

        //    mocker.GetMock<IEarningsVersionValidator>()
        //        .Verify(p => p.IsLatest(message), Times.Once);
        //}

        //[Test]
        //public async Task Does_Not_Process_Received_Earnings_If_Is_Not_Latest_Earnings_For_Training()
        //{
        //    var handler = mocker.CreateInstance<GSLCalculatePaymentsHandler>();
        //    mocker.GetMock<IEarningsVersionValidator>()
        //        .Setup(v => v.IsLatest(message))
        //        .ReturnsAsync(false);

        //    await handler.HandleGslCalculatePaymentsMessage(message);
            
        //    mocker.GetMock<INewReceivedEarningsProcessor>()
        //        .Verify(v => v.ProcessEarnings(message), Times.Never);
        //}

        [Test]
        public async Task Uses_Processor_To_Process_Received_Earnings()
        {
            // Arrange
            var handler = mocker.CreateInstance<GSLCalculatePaymentsHandler>();
            // Act
            await handler.HandleGslCalculatePaymentsMessage(message);

            mocker.GetMock<IReceivedEarningsProcessor>()
                .Verify(p => p.ProcessEarnings(message), Times.Once);   
        }
    }
}
