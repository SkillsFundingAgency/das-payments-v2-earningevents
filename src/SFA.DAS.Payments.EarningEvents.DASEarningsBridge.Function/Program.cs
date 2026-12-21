using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SFA.DAS.Payments.EarningEvents.Data;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Handlers;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Infrastructure.Configuration;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Validators;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Function;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Configuration.AddJsonFile("local.settings.json", optional: true, reloadOnChange: true);

builder.Configuration.AddEnvironmentVariables();

builder.Services
    .AddOptions<EarningsBridgeConfiguration>()
    .Bind(builder.Configuration)
    .ValidateOnStart();

builder.Services.AddSingleton<IEarningsBridgeConfiguration>(sp =>
    sp.GetRequiredService<IOptions<EarningsBridgeConfiguration>>().Value);

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

builder.Services.AddDbContext<IEarningsDataContext, EarningsDataContext>((sp, options) =>
{
    var config = sp.GetService<IEarningsBridgeConfiguration>();
    if (String.IsNullOrWhiteSpace(config.PaymentsConnectionString))
    {
        throw new InvalidOperationException("PaymentsConnectionString is required");
    }
    options.UseSqlServer(config.PaymentsConnectionString);
});

//builders
builder.Services.AddScoped<IEarningEventBuilderFactory, EarningEventBuilderFactory>();
builder.Services.AddScoped<ApprenticeshipEarningEventBuilder>();
builder.Services.AddScoped<ShortCourseEarningEventBuilder>();
builder.Services.AddScoped<FunctionalSkillEarningEventBuilder>();

//mappers
builder.Services.AddScoped<IGSLApprenticeshipsMapper, GSLApprenticeshipsMapper>();
builder.Services.AddScoped<IGSLShortCoursesMapper, GSLShortCoursesMapper>();
builder.Services.AddScoped<IGSLFunctionalSkillMapper, GSLFunctionalSkillMapper>();
builder.Services.AddScoped<IReceivedEarningsMapper, ReceivedEarningsMapper>();

//validators
builder.Services.AddScoped<IEarningsVersionValidator, EarningsVersionValidator>();
builder.Services.AddScoped<ICalculateGSLPaymentsValidator, CalculateGSLPaymentsValidator>();

//processors
builder.Services.AddScoped<IEarningsProcessor, EarningsProcessor>();
builder.Services.AddScoped<IReceivedEarningsProcessor, ReceivedEarningsProcessor>();
builder.Services.AddScoped<IExistingEarningsProcessor, ExistingEarningsProcessor>();





builder.Services.AddScoped<ICalculateGrowthAndSkillsPaymentsHandler, CalculateGrowthAndSkillsPaymentsHandler>();

builder.Services.AddScoped<IEarningsRepository, EarningsRepository>();
//builder.Services.AddScoped<GSLApprenticeshipPaymentsProcessor>();
//builder.Services.AddScoped<GSLShortCoursePaymentsProcessor>();
//builder.Services.AddScoped<GSLFunctionalSkillProcessor>();
//builder.Services.AddScoped<UnsupportedLearningTypeProcessor>();
//builder.Services.AddScoped<IGSLProcessor,GSLApprenticeshipPaymentsProcessor>();
//builder.Services.AddScoped<IGSLProcessor, GSLShortCoursePaymentsProcessor>();
//builder.Services.AddScoped<IGSLProcessor, GSLFunctionalSkillProcessor>();
//builder.Services.AddScoped<IGSLProcessorFactory, GSLProcessorFactory>();


builder.Services.AddHttpClient<ICollectionPeriodApiClient, CollectionPeriodApiClient>((sp, client) =>
{
    var config = sp.GetService<IEarningsBridgeConfiguration>();
    client.BaseAddress = new Uri(config.CollectionPeriodApiBaseAddress);
});

builder.Services.AddAzureClients( clientBuilder =>
{
    var config = builder.Configuration.Get<EarningsBridgeConfiguration>();
    clientBuilder.AddServiceBusClient(config.DASServiceBusConnectionString)
        .ConfigureOptions(options =>
        {
            options.TransportType = config.UseWebSockets ? ServiceBusTransportType.AmqpWebSockets : ServiceBusTransportType.AmqpTcp;
        });
});

builder.Services.AddScoped<IPaymentsServiceBusPublisher, PaymentsServiceBusPublisher>((sp) =>
{
    var config = sp.GetService<IEarningsBridgeConfiguration>();
    return new PaymentsServiceBusPublisher(config.ServiceBusConnectionString);
});

builder.Services.AddScoped<ICollectionPeriodService, CollectionPeriodService>();
builder.Services.AddHostedService<ServiceBusQueueManager>();




builder.Services.AddScoped<IEarningsVersionValidator, EarningsVersionValidator>();

//builder.Services.AddScoped<IGSLEarningsService, GSLEarningsService>();
//builder.Services.AddScoped<IPendingEarningsReprocessor, PendingEarningsReprocessor>();

//builder.Services.AddScoped<IGrowthAndSkillsMapper, GrowthAndSkillsMapper>();

builder.Build().Run();
