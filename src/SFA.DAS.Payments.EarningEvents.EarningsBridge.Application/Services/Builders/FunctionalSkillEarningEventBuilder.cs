// ReSharper disable InconsistentNaming

using SFA.DAS.Payments.EarningEvents.Messages.Events;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;

public class FunctionalSkillEarningEventBuilder : IEarningEventBuilder
{
    public EarningEvent Map(CalculateGrowthAndSkillsPayments source, short academicYear, byte period)
    {
        throw new NotImplementedException();
    }
}

