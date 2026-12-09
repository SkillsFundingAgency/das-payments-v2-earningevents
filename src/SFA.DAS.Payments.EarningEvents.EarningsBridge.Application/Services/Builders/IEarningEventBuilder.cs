// ReSharper disable InconsistentNaming

using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.Messages.Common.Events;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;

public interface IEarningEventBuilder
{
    IEarningEvent Build(CalculateGrowthAndSkillsPayments source, short academicYear, byte period);
}




