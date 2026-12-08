// ReSharper disable InconsistentNaming

using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;

public interface IEarningEventBuilder
{
    Messages.Events.EarningEvent Map(CalculateGrowthAndSkillsPayments source, short academicYear, byte period);
}




