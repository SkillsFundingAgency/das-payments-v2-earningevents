using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SFA.DAS.Payments.EarningEvents.Data;
using SFA.DAS.Payments.EarningEvents.Model;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories
{
    public class EarningsRepository : IEarningsRepository
    {
        private readonly IEarningsDataContext _earningsDataContext;
        private readonly ILogger<EarningsRepository> _logger;
        
        public EarningsRepository(IEarningsDataContext earningsDataContext, ILogger<EarningsRepository> logger)
        {
            _earningsDataContext = earningsDataContext;
            _logger = logger;
        }

        public async Task SaveEarnings(GrowthAndSkillsEarningModel growthAndSkillsEarningModel)
        {
            try
            {
                _earningsDataContext.GrowthAndSkillsEarnings.Add(growthAndSkillsEarningModel);
                await _earningsDataContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error while storing earnings to database", ex);
            }
        }


        public async Task<Guid> GetReceivedEarningId(long ukprn, long uln, CourseType courseType, string courseCode, Guid learningKey)
        {
            try
            {
                var receivedEarnings = await _earningsDataContext.ReceivedEarnings
                    .Where(x => x.UKPRN == ukprn && x.LearnerUln == uln && x.CourseCode == courseCode && x.LearningKey == learningKey)
                    .ToListAsync();
                if (receivedEarnings.Count > 1)
                {
                    _logger.LogWarning($"Multiple received earnings found for UKPRN: {ukprn}, ULN: {uln}, CourseCode: {courseCode}, Learning Key: {learningKey}. Returning the first one.");
                }
                return receivedEarnings.FirstOrDefault()?.EarningsId ?? Guid.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while querying ReceivedEarnings data. Exception: {ex.Message}");
                throw;
            }
        }

        public async Task<List<GrowthAndSkillsEarningModel>> GetGrowthAndSkillsEarnings(long ukPrn, long uln, string courseCode)
        {
            try
            {
                var results =  await _earningsDataContext.GrowthAndSkillsEarnings
                    .Where(x => x.UKPRN == ukPrn && x.LearnerUln == uln && x.CourseCode == courseCode)
                    .ToListAsync();
                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while querying GrowthAndSkills data. Exception: {ex.Message}");
                throw;
            }
        }

        public async Task SaveEarnings(ReceivedEarning receivedEarnings)
        {
            try
            {
                if (receivedEarnings.Id == 0)
                    _earningsDataContext.ReceivedEarnings.Add(receivedEarnings);
                await _earningsDataContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Error while storing earnings to database");
                throw;
            }
        }

        public async Task SaveProcessedOn(Guid receivedEarningsId, short academicYear, byte collectionPeriod, Guid pv2EarningsId, DateTime processedOn)
        {
            var internalEarningsId = await _earningsDataContext.ReceivedEarnings
                .Where(x => x.EarningsId == receivedEarningsId)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (internalEarningsId == 0)
                throw new InvalidOperationException($"Received earning not found: {receivedEarningsId}");

            await _earningsDataContext.ExecuteSqlRawAsync($"delete from Payments2.ReceivedEarningProcessedCollectionPeriod where ReceivedEarningId = {internalEarningsId} and AcademicYear = {academicYear} and CollectionPeriod = {collectionPeriod}");
            
            _earningsDataContext.ReceivedEarningProcessedCollectionPeriods.Add(
                new ReceivedEarningProcessedCollectionPeriod 
                {
                    AcademicYear = academicYear,
                    CollectionPeriod = collectionPeriod,
                    InternalEarningId = pv2EarningsId,
                    ProcessedOn = processedOn,
                    ReceivedEarningId = internalEarningsId
                });
            await _earningsDataContext.SaveChangesAsync();
        }

        public async Task<List<GrowthAndSkillsEarningModel>> GetUnprocessedEarningsForCollectionPeriod(short academicYear, byte collectionPeriod)
        {
            try
            {
                return await _earningsDataContext.GrowthAndSkillsEarnings
                    .Include(x => x.PricePeriods)
                    .Where(x => x.PricePeriods.Any(p => p.AcademicYear == academicYear)
                                && !_earningsDataContext.GrowthAndSkillsEarningsProcessing.Any(p =>
                                    p.GrowthAndSkillsEarningId == x.EarningsId
                                    && p.AcademicYear == academicYear
                                    && p.CollectionPeriod == collectionPeriod
                                    && p.ProcessedOn != null))
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while querying unprocessed GrowthAndSkills earnings for AcademicYear {academicYear}, CollectionPeriod {collectionPeriod}. Exception: {ex.Message}");
                throw;
            }
        }

        public async Task MarkEarningProcessed(Guid earningsId, short academicYear, byte collectionPeriod, DateTime processedOn)
        {
            try
            {
                var existingRecord = await _earningsDataContext.GrowthAndSkillsEarningsProcessing
                    .FirstOrDefaultAsync(x => x.GrowthAndSkillsEarningId == earningsId
                                               && x.AcademicYear == academicYear
                                               && x.CollectionPeriod == collectionPeriod);

                if (existingRecord == null)
                {
                    _earningsDataContext.GrowthAndSkillsEarningsProcessing.Add(new GrowthAndSkillsEarningsProcessingModel
                    {
                        GrowthAndSkillsEarningId = earningsId,
                        AcademicYear = academicYear,
                        CollectionPeriod = collectionPeriod,
                        ProcessedOn = processedOn
                    });
                }
                else
                {
                    existingRecord.ProcessedOn = processedOn;
                }

            }
            catch (Exception ex)
            {

                _logger.LogError($"Error while marking GrowthAndSkills earning {earningsId} as processed for AcademicYear {academicYear}, CollectionPeriod {collectionPeriod}. Exception: {ex.Message}");
                throw;
            }
        }

        public async Task MarkPricePeriodsProcessed(Guid earningsId, short academicYear, DateTime processedOn)
        {
            try
            {
                var pricePeriods = await _earningsDataContext.GrowthAndSkillsEarningPricePeriods
                    .Where(x => x.GrowthAndSkillsEarningsId == earningsId
                                && x.AcademicYear == academicYear)
                    .ToListAsync();

                foreach (var pricePeriod in pricePeriods)
                {
                    pricePeriod.ProcessedOn = processedOn;
                }

                await _earningsDataContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while marking GrowthAndSkills price periods for earning {earningsId} as processed for AcademicYear {academicYear}. Exception: {ex.Message}");
                throw;
            }
        }
    }
}
