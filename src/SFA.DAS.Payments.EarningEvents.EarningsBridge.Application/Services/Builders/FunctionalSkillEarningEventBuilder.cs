// ReSharper disable InconsistentNaming

using SFA.DAS.Payments.EarningEvents.Messages.Events;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.Messages.Common.Events;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;

public class FunctionalSkillEarningEventBuilder : IEarningEventBuilder
{
    public IEarningEvent Build(CalculateGrowthAndSkillsPayments source, short academicYear, byte period)
    {
        throw new NotImplementedException();
    }
}

