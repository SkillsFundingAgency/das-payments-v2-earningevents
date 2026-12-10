using Microsoft.Extensions.Logging;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Handlers
{
    public interface ICalculateGrowthAndSkillsPaymentsHandler 
    {
        Task HandleMessage(CalculateGrowthAndSkillsPayments message, bool isReprocessing = false);
    }

    public class CalculateGrowthAndSkillsPaymentsHandler: ICalculateGrowthAndSkillsPaymentsHandler
    {
        private IReceivedEarningsProcessor _earningsProcessor;
        private ILogger<CalculateGrowthAndSkillsPaymentsHandler> _logger;

        public CalculateGrowthAndSkillsPaymentsHandler(
            IReceivedEarningsProcessor earningsProcessor,
            ILogger<CalculateGrowthAndSkillsPaymentsHandler> logger)
        {
            _earningsProcessor = earningsProcessor;
            _logger = logger;
        }

        public async Task HandleMessage(CalculateGrowthAndSkillsPayments message, bool isReprocessing = false)
        {
            try
            {
                _logger.LogDebug($"Processing CalculateGrowthAndSkillsPayments message.  Message Id: {message.EarningsId}. Ukprn: {message.UKPRN}, Learner Key: {message.Learner?.LearnerKey}");
                await _earningsProcessor.ProcessEarnings(message);
                _logger.LogInformation($"Processed CalculateGrowthAndSkillsPayments message.  Message Id: {message.EarningsId}. Ukprn: {message.UKPRN}, Learner Key: {message.Learner?.LearnerKey}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to handle calculate GSL payments message. Error: {ex.Message}");
                throw;
            }           

            //save the earnings

            //_repository.SaveEarnings()

            //var growthAndSkillsEarningModel = _growthAndSkillsMapper.MapToGrowthAndSkillsEarningModel(message);

            //var openCollectionPeriods = await _collectionPeriodService.GetOpenCollectionPeriods();

            //if (!openCollectionPeriods.Any())
            //{
            //    await _repository.SaveEarnings(growthAndSkillsEarningModel);
            //    return;
            //}

            //foreach (var earning in growthAndSkillsEarningModel.PricePeriods)
            //{
            //    if (openCollectionPeriods.Any(x => x.AcademicYear == earning.AcademicYear))
            //    {
            //        earning.ProcessedOn = DateTime.UtcNow;
            //    }
            //}

            //var processor = _gslProcessorFactory.CreateGSLProcessor(growthAndSkillsEarningModel.CourseType);
            //await processor.Process(message, openCollectionPeriods);

            //var matchingOpenPeriods = openCollectionPeriods
            //    .Where(period => growthAndSkillsEarningModel.PricePeriods.Any(pricePeriod => pricePeriod.AcademicYear == period.AcademicYear))
            //    .ToList();

            //foreach (var period in matchingOpenPeriods)
            //{
            //    await _repository.MarkEarningProcessed(growthAndSkillsEarningModel.EarningsId, period.AcademicYear, (byte)period.Period, DateTime.UtcNow);
            //    if (isReprocessing)
            //    {
            //        await _repository.MarkPricePeriodsProcessed(growthAndSkillsEarningModel.EarningsId, period.AcademicYear, DateTime.UtcNow);
            //    }
            //}

            //if (!isReprocessing)
            //{
            //    await _repository.SaveEarnings(growthAndSkillsEarningModel);
            //}
        }
    }
}

