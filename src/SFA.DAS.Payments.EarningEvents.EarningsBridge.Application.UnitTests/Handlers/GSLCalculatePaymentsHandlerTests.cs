using Castle.Core.Logging;
using Moq;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Handlers;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Validators;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.UnitTests.Handlers
{
    [TestFixture]
    public class GSLCalculatePaymentsHandlerTests
    {
        private Moq.AutoMock.AutoMocker mocker;

        [SetUp]
        public void Setup()
        {
            mocker = new Moq.AutoMock.AutoMocker();
        }

        [Test]
        public async Task Validates_GSLCalculatePaymentsMessage()
        {
            // Arrange
            var message = new CalculateGrowthAndSkillsPayments();
            var handler = mocker.CreateInstance<GSLCalculatePaymentsHandler>();
            // Act
            await handler.HandleGslCalculatePaymentsMessage(message);
            // Assert
            mocker.GetMock<ICalculateGSLPaymentsValidator>()
                .Verify(v => v.Validate(message), Times.Once);
        }

        [Test]
        public async Task Uses_Processor_To_Process_Received_Earnings()
        {
            // Arrange
            var message = new CalculateGrowthAndSkillsPayments();
            var handler = mocker.CreateInstance<GSLCalculatePaymentsHandler>();
            // Act
            await handler.HandleGslCalculatePaymentsMessage(message);

            mocker.GetMock<IReceivedEarningsProcessor>()
                .Verify(p => p.ProcessEarnings(message), Times.Once);   
        }
    }
}
