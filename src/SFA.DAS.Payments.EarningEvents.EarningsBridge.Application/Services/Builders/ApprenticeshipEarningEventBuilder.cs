// ReSharper disable InconsistentNaming

using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.EarningEvents.Messages.Events;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.Messages.Common.Events;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;

public class ApprenticeshipEarningEventBuilder : IEarningEventBuilder
{
    private readonly IGSLApprenticeshipsMapper mapper;

    public ApprenticeshipEarningEventBuilder(IGSLApprenticeshipsMapper mapper)
    {
        this.mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public IEarningEvent Build(CalculateGrowthAndSkillsPayments source, short academicYear, byte period)
    {
        //TODO: Tidy up and move the code out of the legacy GSL Mappers        
        var earningEvent = new GSLApprenticeshipEarningsEvent();
        mapper.Map(source, academicYear, period, earningEvent);
        return earningEvent;
    }
}

