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
    public async Task<bool> IsLatest(CalculateGrowthAndSkillsPayments newEarnings)
    {
        //var existingEarningId = await GetExistingEarningId(courseType);
        throw new NotImplementedException();
    }

    private async Task<Guid?> GetExistingEarningId(CourseType courseType)
    {
        // Implementation for fetching existing earning ID based on course type
        throw new NotImplementedException();
    }
}
