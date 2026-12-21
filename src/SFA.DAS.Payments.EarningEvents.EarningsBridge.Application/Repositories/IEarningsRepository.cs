using Microsoft.EntityFrameworkCore.Metadata.Conventions.Infrastructure;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.EarningEvents.Model;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;

public interface IEarningsRepository
{
//    Task SaveEarnings(GrowthAndSkillsEarningModel growthAndSkillsEarningModel);
    Task SaveEarnings(ReceivedEarning receivedEarnings);
  //  Task<List<GrowthAndSkillsEarningModel>> GetGrowthAndSkillsEarnings(long ukPrn, long uln, string courseCode);
    Task<ReceivedEarning?> GetReceivedEarning(long ukprn, long uln, Guid learningKey, CourseType courseType, string courseCode);
    Task<Guid> GetReceivedEarningId(long ukprn, long uln, CourseType courseType, string courseCode, Guid learningKey);
    //Task<List<GrowthAndSkillsEarningModel>> GetUnprocessedEarningsForCollectionPeriod(short academicYear, byte collectionPeriod);
    Task<List<long>> GetUnProcessedProviders(short academicYear, byte collectionPeriod);
    Task<List<ReceivedEarning>> GetUnProcessedEarningsForProvider(long ukprn, short academicYear, byte collectionPeriod);
    //Task MarkEarningProcessed(Guid earningsId, short academicYear, byte collectionPeriod, DateTime processedOn);
    //Task MarkPricePeriodsProcessed(Guid earningsId, short academicYear, DateTime processedOn);
    Task SaveProcessedOn(Guid receivedEarningsId, short academicYear, byte collectionPeriod, Guid pv2EarningsId, DateTime processedOn);
}