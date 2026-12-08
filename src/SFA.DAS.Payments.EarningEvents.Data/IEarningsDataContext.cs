
using Microsoft.EntityFrameworkCore;
using SFA.DAS.Payments.EarningEvents.Model;

namespace SFA.DAS.Payments.EarningEvents.Data
{
    public interface IEarningsDataContext
    {
        DbSet<ReceivedEarning> ReceivedEarnings { get; set; }
        DbSet<ReceivedEarningProcessedCollectionPeriod> ReceivedEarningProcessedCollectionPeriods { get; set; }

        DbSet<GrowthAndSkillsEarningModel> GrowthAndSkillsEarnings { get; set; }
        DbSet<GrowthAndSkillsEarningPricePeriodModel> GrowthAndSkillsEarningPricePeriods { get; set; }
        DbSet<GrowthAndSkillsEarningsProcessingModel> GrowthAndSkillsEarningsProcessing { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken));
        int SaveChanges();
        Task<int> ExecuteSqlRawAsync(string rawSql,CancellationToken cancellationToken = default(CancellationToken));

    }
}
