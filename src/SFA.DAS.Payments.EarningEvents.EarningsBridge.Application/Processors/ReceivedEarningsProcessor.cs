using Microsoft.Azure.Amqp.Encoding;
using Microsoft.Extensions.Logging;
using SFA.DAS.Payments.Core.Logging;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Handlers;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Validators;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.EarningEvents.Model;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors
{
    public interface IReceivedEarningsProcessor 
    {
        Task ProcessEarnings(CalculateGrowthAndSkillsPayments earnings);
    }


    public class ReceivedEarningsProcessor: IReceivedEarningsProcessor
    {
        private readonly ILogger<ReceivedEarningsProcessor> logger;
        private readonly ICalculateGSLPaymentsValidator validator;
        private readonly IEarningsVersionValidator versionValidator;
        private readonly IReceivedEarningsMapper mapper;
        private readonly IEarningsRepository repository;
        private readonly ICollectionPeriodService collectionPeriodService;
        private readonly IEarningsProcessor earningsProcessor;

        public ReceivedEarningsProcessor(ILogger<ReceivedEarningsProcessor> logger,
            ICalculateGSLPaymentsValidator validator,
            IEarningsVersionValidator versionValidator,
            IReceivedEarningsMapper mapper, 
            IEarningsRepository repository,
            ICollectionPeriodService collectionPeriodService,
            IEarningsProcessor earningsProcessor)
        {
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
            this.versionValidator = versionValidator ?? throw new ArgumentNullException(nameof(versionValidator));
            this.mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
            this.collectionPeriodService = collectionPeriodService ?? throw new ArgumentNullException(nameof(collectionPeriodService));
            this.earningsProcessor = earningsProcessor ?? throw new ArgumentNullException(nameof(earningsProcessor));
        }

        public async Task ProcessEarnings(CalculateGrowthAndSkillsPayments message) 
        {
            ValidateEarnings(message);
            if (!await EnsureEarningsAreLatest(message))
                return;

            //store earnings
            await StoreEarnings(message);

            //processEarnings
            await earningsProcessor.Process(message);
        }

        private async Task StoreEarnings(CalculateGrowthAndSkillsPayments message)
        {

            var receivedEarnings = await repository.GetReceivedEarning(message.UKPRN, message.Learner.ULN, 
                message.Training.LearningKey, message.Training.CourseType.ToModelCourseType(), message.Training.CourseCode) ?? new ReceivedEarning(); 
            mapper.Map(message, receivedEarnings);
            await repository.SaveEarnings(receivedEarnings);
        }

        private void ValidateEarnings(CalculateGrowthAndSkillsPayments earnings)
        {
            try
            {
                validator.Validate(earnings);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to validate calculate GSL payments message!!! Error: {ex.Message}");
                throw;
            }
        }

        private async Task<bool> EnsureEarningsAreLatest(CalculateGrowthAndSkillsPayments message)
        {
            try
            {
                if (await versionValidator.IsLatest(message))
                    return true;
                logger.LogWarning($"Discarding earnings that are older than current earnings. Ukprn: {message.UKPRN}, Uln: {message.Learner.ULN}, Course Type: {message.Training.CourseType}, Course Code: {message.Training.CourseCode}");
                return false;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to validate that the earnings are the latest version of earnings for this training!!! Error: {ex.Message}");
                throw;
            }
        }
    }
}

