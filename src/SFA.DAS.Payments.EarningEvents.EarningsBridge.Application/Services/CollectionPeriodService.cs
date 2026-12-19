
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.Model.Core.Entities;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services
{
    public class CollectionPeriodService : ICollectionPeriodService
    {
        private readonly ICollectionPeriodApiClient _collectionPeriodApiClient;

        public CollectionPeriodService(ICollectionPeriodApiClient collectionPeriodApiClient)
        {
            _collectionPeriodApiClient = collectionPeriodApiClient;
        }

        public async Task<List<CollectionPeriodModel>> GetOpenCollectionPeriods()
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

                collectionPeriods.AddRange(collectionYearWithPeriods.Periods.Select(period =>
                    new CollectionPeriodModel { AcademicYear = collectionYear.Year, Period = period.Period, Status = CollectionPeriodStatus.Open, Id = period.Id }));
            }
            return collectionPeriods;
        }        
    }
}
