using Microsoft.Extensions.Logging;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Repositories;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;
using SFA.DAS.Payments.EarningEvents.Messages.Events;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.Model.Core.Entities;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Processors
{
    public interface IEarningsProcessor
    {
        Task Process(CalculateGrowthAndSkillsPayments message);
        Task Process(CalculateGrowthAndSkillsPayments message, short academicYear, byte collectionPeriod);
    }

    public class EarningsProcessor: IEarningsProcessor
    {
        private readonly ILogger<EarningsProcessor> logger;
        private readonly ICollectionPeriodService collectionPeriodService;
        private readonly IEarningsRepository repository;
        private readonly IEarningEventBuilderFactory factory;
        private readonly IPaymentsServiceBusPublisher messagePublisher;

        public EarningsProcessor(ILogger<EarningsProcessor> logger, ICollectionPeriodService collectionPeriodService, 
            IEarningsRepository repository, IEarningEventBuilderFactory factory, 
            IPaymentsServiceBusPublisher messagePublisher) 
        {
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this.collectionPeriodService = collectionPeriodService ?? throw new ArgumentNullException(nameof(collectionPeriodService));
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
            this.factory = factory ?? throw new ArgumentNullException(nameof(factory));
            this.messagePublisher = messagePublisher ?? throw new ArgumentNullException(nameof(messagePublisher));
        }
        public async Task Process(CalculateGrowthAndSkillsPayments message)
        {
            //get open collection periods
            var openCollectionPeriods = await collectionPeriodService
                .GetOpenCollectionPeriods();
            if (openCollectionPeriods == null)
                return;
            
            foreach (var openPeriod in openCollectionPeriods)
            {
                await Process(message, openPeriod);
            }
        }

        public async Task Process(CalculateGrowthAndSkillsPayments message, short academicYear, byte collectionPeriod)
        {
            await Process(message, new CollectionPeriodModel { AcademicYear = academicYear, Period = collectionPeriod });
        }

        private async Task Process(CalculateGrowthAndSkillsPayments message, CollectionPeriodModel openPeriod)
        {
            logger.LogDebug($"Processing earnings earning event Ukprn: {message.UKPRN} Id: {message.EarningsId} for Year: {openPeriod.AcademicYear} Period: {openPeriod.Period}");
            var earningEventId = UUIDNext.Uuid.NewDatabaseFriendly(UUIDNext.Database.SqlServer);
            //  map to destination earning event
            var builder = factory.Create(message.Training.CourseType);
            var earningEvent = builder.Build(message, openPeriod.AcademicYear, openPeriod.Period);
            //  publish earning event
            await messagePublisher.Publish(earningEvent);
            await PublishDasEarningsReceived(message, openPeriod);
            await repository.SaveProcessedOn(message.EarningsId, openPeriod.AcademicYear, openPeriod.Period, earningEventId, DateTime.UtcNow);
            logger.LogInformation($"Finished processing earning event Ukprn: {message.UKPRN} Id: {message.EarningsId} for Year: {openPeriod.AcademicYear} Period: {openPeriod.Period}");
        }

        private async Task PublishDasEarningsReceived(CalculateGrowthAndSkillsPayments message, CollectionPeriodModel openPeriod)
        {
            await messagePublisher.Publish(new DasEarningsReceivedEvent 
            { 
                CollectionPeriod = new Payments.Model.Core.CollectionPeriod { AcademicYear = openPeriod.AcademicYear, Period = openPeriod.Period },                
                CourseCode = message.Training.CourseCode,
                EarningsId = message.EarningsId,
                LearningAimReference = message.Training.CourseReference,
                UKPRN = message.UKPRN,
                ULN = message.Learner.ULN
            });
        }
    }
}

