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
        var existingEarnings = await earningsRepository.GetReceivedEarningId(newEarnings.UKPRN,
            newEarnings.Learner.ULN, newEarnings.Training.CourseType.ToModelCourseType(),
            newEarnings.Training.CourseCode, newEarnings.Training.LearningKey);

        if (existingEarnings == Guid.Empty)
        {
            logger.LogDebug($"No earnings found for Ukprn: {newEarnings.UKPRN}, Course Type: {newEarnings.Training.CourseType}, Course Code: {newEarnings.Training.CourseCode}");
                return true;
        }

        return false;
    }

    private async Task<Guid?> GetExistingEarningId(CourseType courseType)
    {
        // Implementation for fetching existing earning ID based on course type
        throw new NotImplementedException();
    }
}
