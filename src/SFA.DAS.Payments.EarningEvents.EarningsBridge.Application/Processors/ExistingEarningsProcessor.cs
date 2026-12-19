using Microsoft.Extensions.Logging;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors
{
    public interface IExistingEarningsProcessor
    {
        Task Process();
    }

    public class ExistingEarningsProcessor : IExistingEarningsProcessor
    {
        private readonly ILogger<ReceivedEarningsProcessor> logger;
        private readonly ICollectionPeriodService collectionPeriodService;
        private readonly IEarningsRepository repository;
        private readonly IEarningsProcessor earningsProcessor;
        private readonly IReceivedEarningsMapper mapper;

        public ExistingEarningsProcessor(ILogger<ReceivedEarningsProcessor> logger, ICollectionPeriodService collectionPeriodService,
            IEarningsRepository repository, IEarningsProcessor earningsProcessor, IReceivedEarningsMapper mapper)
        {
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this.collectionPeriodService = collectionPeriodService ?? throw new ArgumentNullException(nameof(collectionPeriodService));
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
            this.earningsProcessor = earningsProcessor ?? throw new ArgumentNullException(nameof(earningsProcessor));
            this.mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task Process()
        {
            //get open periods
            var openPeriods = await collectionPeriodService.GetOpenCollectionPeriods();
            if (!openPeriods.Any())
            {
                logger.LogInformation("No open collection periods.");
                return;
            }

            foreach (var period in openPeriods)
                await ProcessPeriod(period.AcademicYear, period.Period);

            //var earnings = await repository.MarkEarningProcessed 


            //process the earnings
        }

        private async Task ProcessPeriod(short academicYear, byte collectionPeriod)
        {

            logger.LogDebug($"Processing existing earnings for period {academicYear}-R{collectionPeriod}");
            var providers = await repository.GetUnProcessedProviders(academicYear, collectionPeriod);
            if (!providers.Any())
            {
                logger.LogWarning($"No unprocessed earnings found for period: {academicYear}-R{collectionPeriod}");
                return;
            }
            logger.LogDebug($"Got {providers.Count} providers to process for period: {academicYear}-R{collectionPeriod}");
            foreach (var provider in providers)
                await ProcessProvider(provider, academicYear, collectionPeriod);
        }

        private async Task ProcessProvider(long ukprn, short academicYear, byte collectionPeriod)
        {
            logger.LogDebug($"Handling unprocessed earnings for provider: {ukprn}, period: {academicYear}-R{collectionPeriod}");
            var earnings = await repository.GetUnProcessedEarningsForProvider(ukprn,academicYear, collectionPeriod);
            if (!earnings.Any())
            {
                logger.LogWarning($"Found no unprocessed earnings for provider {ukprn} for period {academicYear}-R{collectionPeriod}");
                return;
            }
            foreach(var receivedEarnings in earnings)
            {
                logger.LogDebug($"Processing earnings for provider: {ukprn}, earnings: {receivedEarnings.EarningsId}, period: {academicYear}-R{collectionPeriod}");
                var message = mapper.Map(receivedEarnings);
                await earningsProcessor.Process(message, academicYear, collectionPeriod);
                logger.LogInformation($"Processed earnings for provider: {ukprn}, earnings: {receivedEarnings.EarningsId}, period: {academicYear}-R{collectionPeriod}");
            }
        }
    }
}

