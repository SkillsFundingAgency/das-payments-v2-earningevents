using Microsoft.Extensions.Logging;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Validators;
using SFA.DAS.Payments.EarningEvents.Messages.Events;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using System.ComponentModel.DataAnnotations;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Handlers
{

    public class GSLCalculatePaymentsHandler : IGSLCalculatePaymentsHandler
    {
        private IReceivedEarningsProcessor _earningsProcessor;
        private ILogger<GSLCalculatePaymentsHandler> _logger;

        public GSLCalculatePaymentsHandler(
            IReceivedEarningsProcessor earningsProcessor,
            ILogger<GSLCalculatePaymentsHandler> logger)
        {
            _earningsProcessor = earningsProcessor;
            _logger = logger;
        }

        public async Task HandleGslCalculatePaymentsMessage(CalculateGrowthAndSkillsPayments message, bool isReprocessing = false)
        {
            try
            {
                await _earningsProcessor.ProcessEarnings(message);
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

