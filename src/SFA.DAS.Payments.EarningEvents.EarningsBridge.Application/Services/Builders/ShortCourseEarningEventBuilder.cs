// ReSharper disable InconsistentNaming

using Microsoft.Azure.Amqp.Encoding;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.EarningEvents.Messages.Events;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.Messages.Common.Events;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;

public class ShortCourseEarningEventBuilder : IEarningEventBuilder
{
    private readonly IGSLShortCoursesMapper mapper;

    public ShortCourseEarningEventBuilder(IGSLShortCoursesMapper mapper)
    {
        this.mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public IEarningEvent Build(CalculateGrowthAndSkillsPayments source, short academicYear, byte period)
    {
        var earningEvent = new GSLShortCourseEarningsEvent();
        mapper.Map(source, new Payments.Model.Core.Entities.CollectionPeriodModel { AcademicYear = academicYear, Period = period }, earningEvent);
        return earningEvent;
    }
}

