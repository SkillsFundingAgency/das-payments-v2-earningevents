
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.Model.Core.Entities;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services
{
    public class CollectionPeriodService : ICollectionPeriodService
    {
        private readonly ICollectionPeriodApiClient _collectionPeriodApiClient;
        private readonly IGrowthAndSkillsMapper _mapper;

        public CollectionPeriodService(ICollectionPeriodApiClient collectionPeriodApiClient, IGrowthAndSkillsMapper mapper)
        {
            _collectionPeriodApiClient = collectionPeriodApiClient;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CollectionPeriodModel>> GetOpenCollectionPeriods()
        {
            var collectionPeriods = new List<CollectionPeriodModel>();
            //TODO: when being used in production the results should be cached in memory using an expiring timeout as the result is not expected to change that often.
            var collectionYears = await _collectionPeriodApiClient.GetOpenCollectionYears();

            foreach (var collectionYear in collectionYears)
            {
                var collectionYearWithPeriods = await _collectionPeriodApiClient.GetOpenCollectionPeriods(collectionYear.Year.ToString());
                if (collectionYearWithPeriods == null || collectionYearWithPeriods.Periods == null)
                {
                    continue;
                }

                collectionPeriods.AddRange(_mapper.MapCollectionYearToCollectionPeriodModels(collectionYearWithPeriods));
            }

            return collectionPeriods;
        }
    }
}
