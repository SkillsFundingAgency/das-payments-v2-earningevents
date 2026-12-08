// ReSharper disable InconsistentNaming
using Microsoft.Extensions.DependencyInjection;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using System;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;

public interface IEarningEventBuilderFactory
{
    IEarningEventBuilder Create(CourseType courseType);
}

public class EarningEventBuilderFactory : IEarningEventBuilderFactory
{
    private readonly IServiceProvider serviceProvider;

    public EarningEventBuilderFactory(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }
    public IEarningEventBuilder Create(CourseType courseType)
    {
        return courseType switch
        {
            CourseType.Apprenticeship => serviceProvider.GetRequiredService<ApprenticeshipEarningEventBuilder>(),
            CourseType.FunctionalSkill => serviceProvider.GetRequiredService<FunctionalSkillEarningEventBuilder>(),
            CourseType.ShortCourse => serviceProvider.GetRequiredService<ShortCourseEarningEventBuilder>(),
            _ => throw new InvalidOperationException($"Unknown course type: {courseType}")
        };
    }
}

