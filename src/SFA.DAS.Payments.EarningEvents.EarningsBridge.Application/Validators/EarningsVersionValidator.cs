using Microsoft.Extensions.Logging;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.Model.Core.OnProgramme;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Validators;

public interface IEarningsVersionValidator
{
    Task<bool> IsLatest(CalculateGrowthAndSkillsPayments newEarnings);
}

public class EarningsVersionValidator : IEarningsVersionValidator
{
    private readonly ILogger<EarningsVersionValidator> logger;
    private readonly IEarningsRepository earningsRepository;

    public EarningsVersionValidator(ILogger<EarningsVersionValidator> logger, IEarningsRepository earningsRepository) 
    {
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        this.earningsRepository = earningsRepository ?? throw new ArgumentNullException(nameof(earningsRepository));
    }

    public async Task<bool> IsLatest(CalculateGrowthAndSkillsPayments newEarnings)
    {
        var existingEarningId = await earningsRepository.GetReceivedEarningId(newEarnings.UKPRN,
            newEarnings.Learner.ULN, newEarnings.Training.CourseType.ToModelCourseType(),
            newEarnings.Training.CourseCode, newEarnings.Training.LearningKey);

        if (existingEarningId == Guid.Empty)
        {
            logger.LogDebug($"No earnings found for Ukprn: {newEarnings.UKPRN}, Course Type: {newEarnings.Training.CourseType}, Course Code: {newEarnings.Training.CourseCode}");
                return true;
        }

        return IsLatest(newEarnings.EarningsId, existingEarningId);
    }

    private bool IsLatest(Guid newEarningId, Guid existingEarningId)
    {
        if (newEarningId == existingEarningId)
        {
            logger.LogDebug($"New earnings ID {newEarningId} is the same as existing earnings ID {existingEarningId}.");
            return false;
        }
        if (!UUIDNext.Tools.UuidDecoder.TryDecodeTimestamp(newEarningId, out var newEarningTime))
            throw new InvalidDataException($"Failed to decode timestamp from new earnings ID: {newEarningId}");

        if (!UUIDNext.Tools.UuidDecoder.TryDecodeTimestamp(existingEarningId, out var existingEarningTime))
            throw new InvalidDataException($"Failed to decode timestamp from existing earnings ID: {existingEarningId}");

        if (newEarningTime < existingEarningTime)
        {
            logger.LogWarning($"New earnings Id {newEarningId} (Time: {newEarningTime}) is older than existing earnings id: {existingEarningId} (Time: {newEarningTime}).");
            return false;
        }
        return true;
    }
}
