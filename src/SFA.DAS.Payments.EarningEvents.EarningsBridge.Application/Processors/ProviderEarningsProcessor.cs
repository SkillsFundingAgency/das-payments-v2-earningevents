using Microsoft.Extensions.Logging;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors
{
    public interface IProviderEarningsProcessor
    {
        Task Process(long ukprn, short academicYear, byte period, CancellationToken cancellationToken = default);
    }

    public class ProviderEarningsProcessor : IProviderEarningsProcessor
    {
        private readonly ILogger<ReceivedEarningsProcessor> logger;
        private readonly IEarningsProcessor earningsProcessor;
        private readonly IEarningsRepository repository;

        public ProviderEarningsProcessor(ILogger<ReceivedEarningsProcessor> logger, IEarningsProcessor earningsProcessor, IEarningsRepository repository)
        {
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this.earningsProcessor = earningsProcessor ?? throw new ArgumentNullException(nameof(earningsProcessor));
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task Process(long ukprn, short academicYear, byte period, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}

