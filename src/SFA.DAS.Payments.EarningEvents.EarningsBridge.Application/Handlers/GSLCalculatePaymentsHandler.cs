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
        private ICalculateGSLPaymentsValidator _validator;
        private IReceivedEarningsProcessor _earningsProcessor;
        private IEarningsVersionValidator _versionValidator;

        private IGrowthAndSkillsMapper _growthAndSkillsMapper; 
        private IEarningsRepository _repository;
        private IGSLEarningsService _gslEarningsService;
        private ICollectionPeriodService _collectionPeriodService;
        private IGSLProcessorFactory _gslProcessorFactory;

        private ILogger<GSLCalculatePaymentsHandler> _logger;

        public GSLCalculatePaymentsHandler(
            ICalculateGSLPaymentsValidator validator,
            IEarningsVersionValidator versionValidator,
            IReceivedEarningsProcessor earningsProcessor,

            IGrowthAndSkillsMapper growthAndSkillsMapper,
            IEarningsRepository repository,
            IGSLEarningsService gslEarningsService,
            ICollectionPeriodService collectionPeriodService,
            IGSLProcessorFactory processorFactory,
            ILogger<GSLCalculatePaymentsHandler> logger)
        {
            _validator = validator;
            _versionValidator = versionValidator;
            _earningsProcessor = earningsProcessor;

            _growthAndSkillsMapper = growthAndSkillsMapper;
            _repository = repository;
            _gslEarningsService = gslEarningsService;
            _collectionPeriodService = collectionPeriodService;
            _gslProcessorFactory = processorFactory;
            _logger = logger;
        }


        private void ValidateEarnings(CalculateGrowthAndSkillsPayments earnings)
        {
            try
            {
                _validator.Validate(earnings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to validate calculate GSL payments message!!! Error: {ex.Message}");
                throw;
            }
        }

        private async Task<bool> EnsureEarningsAreLatest(CalculateGrowthAndSkillsPayments earnings)
        {
            try
            {
                if (await _versionValidator.IsLatest(earnings))
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to validate that the earnings are the latest version of earnings for this training!!! Error: {ex.Message}");
                throw;
            }
        }

        public async Task HandleGslCalculatePaymentsMessage(CalculateGrowthAndSkillsPayments message, bool isReprocessing = false)
        {
            try
            {
                ValidateEarnings(message);
                if (!await _versionValidator.IsLatest(message)) {
                    _logger.LogWarning($"Discarding earnings that are older than current earnings. Ukprn: {message.UKPRN}, Uln: {message.Learner.ULN}, Course Type: {message.Training.CourseType}, Course Code: {message.Training.CourseCode}");
                    return;
                }
                await _earningsProcessor.ProcessEarnings(message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to handle calculate GSL payments message. Error: {ex.Message}");
                throw;
            }



            //if (!isReprocessing)
            //{
            //    // Check if earnings in DB are the latest
            //    var earningsId = await _repository.GetReceivedEarningEarningsId(message.UKPRN, message.Learner.ULN, message.Training.CourseType.ToModelCourseType(), message.Training.CourseCode, message.Training.CourseReference);
            //    var earningsAreLatest = _gslEarningsService.CheckEarningsAreLatest(earningsId, message.EarningsId);

            //    try
            //    {
            //        // Check if earnings in DB are the latest
            //        var dbEarnings = await _repository.GetGrowthAndSkillsEarnings(ukPrn: message.UKPRN, uln: message.Learner.ULN, courseCode: message.Training.CourseCode);
            //        var earningsAreLatest = _gslEarningsService.CheckEarningsAreLatest(dbEarnings, message.EarningsId);
            //        if (!earningsAreLatest)
            //        {
            //            _logger.LogWarning("Earnings received are not the latest. " +
            //                                   "Skipping processing for message with EarningsId: {EarningsId}, UKPRN: {UKPRN}, ULN: {ULN}, CourseCode: {CourseCode}",
            //                message.EarningsId, message.UKPRN, message.Learner.ULN, message.Training.CourseCode);
            //            return; // If earnings are not the latest, don't proceed
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        _logger.LogError(ex, "An error occurred while processing CalculateGrowthAndSkillsPayments with " +
            //                             "EarningsId: {EarningsId}, UKPRN: {UKPRN}, ULN: {ULN}, CourseCode: {CourseCode}",
            //            message.EarningsId, message.UKPRN, message.Learner.ULN, message.Training.CourseCode);
            //        throw;
            //    }
            //}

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

