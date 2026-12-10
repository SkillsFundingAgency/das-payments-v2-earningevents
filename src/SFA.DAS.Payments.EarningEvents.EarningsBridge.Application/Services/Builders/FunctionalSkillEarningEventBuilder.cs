// ReSharper disable InconsistentNaming

using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.EarningEvents.Messages.Events;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.Messages.Common.Events;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;

public class FunctionalSkillEarningEventBuilder : IEarningEventBuilder
{
    private readonly IGSLFunctionalSkillMapper mapper;

    public FunctionalSkillEarningEventBuilder(IGSLFunctionalSkillMapper mapper)
    {
        this.mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public IEarningEvent Build(CalculateGrowthAndSkillsPayments source, short academicYear, byte period)
    {
        var earningEvent = new GSLFunctionalSkillEarningsEvent();
        mapper.Map(source, new Payments.Model.Core.Entities.CollectionPeriodModel { AcademicYear = academicYear, Period = period }, earningEvent);
        return earningEvent;
    }
}

