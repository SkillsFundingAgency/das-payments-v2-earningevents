using Microsoft.Extensions.Logging;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Handlers;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Validators;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services
{
    public interface IReceivedEarningsProcessor 
    {
        Task ProcessEarnings(CalculateGrowthAndSkillsPayments earnings);
    }

    public class ReceivedEarningsProcessor: IReceivedEarningsProcessor
    {
        private readonly ILogger<ReceivedEarningsProcessor> logger;

        //private readonly IGSLEarningsService gslEarningsService;
        //private readonly ICollectionPeriodService collectionPeriodService;
        private readonly ICalculateGSLPaymentsValidator validator;

        public ReceivedEarningsProcessor(ILogger<ReceivedEarningsProcessor> logger, ICalculateGSLPaymentsValidator validator/*, IGSLEarningsService gslEarningsService, ICollectionPeriodService collectionPeriodService*/)
        {
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        public async Task ProcessEarnings(CalculateGrowthAndSkillsPayments earnings) 
        {
            throw new NotImplementedException();
        }
    }
}

