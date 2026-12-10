using SFA.DAS.Payments.EarningEvents.Messages;
using SFA.DAS.Payments.EarningEvents.Messages.Events;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.EarningEvents.Model;
using SFA.DAS.Payments.Messages.Common.Events;
using SFA.DAS.Payments.Model.Core;
using SFA.DAS.Payments.Model.Core.Entities;
using System.Data.SqlTypes;
using UUIDNext;
using Common = SFA.DAS.Payments.Model.Core;
using EmployerType = SFA.DAS.Payments.EarningEvents.Messages.External.EmployerType;
using LearningType = SFA.DAS.Payments.Model.Core.Entities.LearningType;
using TrainingStatus = SFA.DAS.Payments.EarningEvents.Messages.External.TrainingStatus;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping
{
    public class GSLShortCoursesMapper : IGSLShortCoursesMapper
    {
        private const int FundingRules2026AgeThreshold = 25;
        private const decimal DefaultSfaContribution = 0.95m;
        public static readonly DateTime FundingRules2026EligibilityDate = new(2026, 8, 1); //TODO: get rid of this


        public void Map(CalculateGrowthAndSkillsPayments source, CollectionPeriodModel openCollectionPeriod, GSLShortCourseEarningsEvent destination)
        {
            MapEventDetails(source,openCollectionPeriod,destination);
            if (!source.Earnings.Any(e => e.AcademicYear == openCollectionPeriod.AcademicYear))
                return;
            destination.Earnings = MapToEarnings(source, openCollectionPeriod.AcademicYear);
            destination.PriceEpisodes = MapToEarningEventPriceEpisodes(source, openCollectionPeriod.AcademicYear);
        }       

        private List<Common.PriceEpisode> MapToEarningEventPriceEpisodes(CalculateGrowthAndSkillsPayments source, short academicYear)
        {
            var priceEpisodes = new List<Common.PriceEpisode>();

            foreach (var earning in source.Earnings.Where(x => x.AcademicYear == academicYear))
            {
                foreach (var pricePeriod in earning.PricePeriods)
                {
                    foreach (var earningPeriod in pricePeriod.Periods)
                    {
                        priceEpisodes.Add(new Common.PriceEpisode
                        {
                            Identifier = BuildPriceEpisodeIdentifier(source.Training, pricePeriod.StartDate),
                            AgreedPrice = pricePeriod.Price,
                            CourseStartDate = source.Training.StartDate,
                            StartDate = source.Training.StartDate,
                            EffectiveTotalNegotiatedPriceStartDate = source.Training.StartDate,
                            PlannedEndDate = source.Training.PlannedEndDate,
                            ActualEndDate = source.Training.ActualEndDate,
                            NumberOfInstalments = pricePeriod.NumberOfInstalments,
                            InstalmentAmount = pricePeriod.InstalmentAmount,
                            CompletionAmount = pricePeriod.CompletionAmount,
                            Completed = (source.Training.TrainingStatus == TrainingStatus.Completed),
                            FundingLineType = BuildFundingLineType(earningPeriod.Employer.EmployerType),
                        });
                    }
                }
            }

            return priceEpisodes;
        }

        private string BuildFundingLineType(EmployerType employerType)
        {
            var employerTypeText = "Levy";
            if (employerType == EmployerType.NonLevy)
            {
                employerTypeText = "Non-Levy";
            }

            return $"GSO Short Courses (Apprenticeship Units) {employerTypeText}";
        }

        private string BuildPriceEpisodeIdentifier(Training training, DateTime startDate)
        {
            return $"{training.CourseCode}-{startDate}";
        }



            private decimal? MapSfaContributionPercentage(EmployerType employerType, Training training)
        {
            return MapSfaContributionPercentage(employerType, training.StartDate, training.AgeAtStartOfTraining);
        }

        private decimal? MapSfaContributionPercentage(EmployerType employerType, DateTime trainingStartDate, byte ageAtStartOfTraining)
        {
            if (employerType == EmployerType.NonLevy)
            {
                return 1m; // 100%
            }

            // If the earning event is for a levy employer and the start date is before the 2026 eligibility date, it is not eligible for recalculation.
            if (trainingStartDate < FundingRules2026EligibilityDate)
            {
                return DefaultSfaContribution;
            }

            if (trainingStartDate >= FundingRules2026EligibilityDate &&
                ageAtStartOfTraining < FundingRules2026AgeThreshold)
            {
                return 1m; // 100% for Levy employers under 25 years old
            }
            if (trainingStartDate >= FundingRules2026EligibilityDate &&
                ageAtStartOfTraining >= FundingRules2026AgeThreshold)
            {
                return 0.75m; // 75% for Levy employers 25 years old and above
            }
            return DefaultSfaContribution; // 95% for Levy employers
        }

        private void MapEventDetails(
            CalculateGrowthAndSkillsPayments source, 
            CollectionPeriodModel openCollectionPeriod, GSLShortCourseEarningsEvent destination)
        {
            destination.JobId = 0;
            destination.EventTime = DateTimeOffset.UtcNow;
            destination.EventId = Uuid.NewDatabaseFriendly(Database.SqlServer);
            destination.ExternalEarningsId = source.EarningsId;
            destination.Ukprn = source.UKPRN;
            destination.Learner = new Common.Learner
            {
                ReferenceNumber = source.Learner.Reference,
                Uln = source.Learner.ULN
            };
            destination.LearningAim = new Common.LearningAim
            {
                Reference = source.Training.CourseReference,
                ProgrammeType = 0,
                StandardCode = 0,
                CourseCode = source.Training.CourseCode,
                FrameworkCode = 0,
                PathwayCode = 0,
                FundingLineType = "",
                SequenceNumber = 0,
                StartDate = source.Training.StartDate,
                LearningType = (LearningType)source.Training.LearningType
            };
            destination.CollectionPeriod = new Common.CollectionPeriod
            {
                AcademicYear = openCollectionPeriod.AcademicYear,
                Period = openCollectionPeriod.Period
            };
            destination.AgeAtStartOfLearning = source.Training.AgeAtStartOfTraining;
            destination.FundingPlatformType = FundingPlatformType.DigitalApprenticeshipService;
            destination.IlrSubmissionDateTime = SqlDateTime.MinValue.Value;
            destination.Earnings = new List<ShortCourseEarning>();
            destination.PriceEpisodes = new List<Common.PriceEpisode>();                
        }

        private IEnumerable<ShortCourseEarning> MapToEarnings(CalculateGrowthAndSkillsPayments source, short academicYear)
        {
            var shortCourseEarnings = new List<ShortCourseEarning>();

            foreach (var earning in source.Earnings.Where(x => x.AcademicYear == academicYear))
            {
                foreach (var pricePeriod in earning.PricePeriods)
                {
                    foreach (var period in pricePeriod.Periods)
                    {
                        shortCourseEarnings.Add(new ShortCourseEarning
                        {
                            Type = (ShortCourseEarningType)period.EarningType,
                            Periods = new List<Common.EarningPeriod>
                            {
                                    new Common.EarningPeriod
                                    {
                                        AccountId = period.Employer.AccountId,
                                        Amount = period.Amount,
                                        TransferSenderAccountId = period.Employer.FundingAccountId != period.Employer.AccountId ? period.Employer.FundingAccountId : null,
                                        ApprenticeshipEmployerType = (ApprenticeshipEmployerType)period.Employer.EmployerType,
                                        Period = period.DeliveryPeriod,
                                        SfaContributionPercentage = MapSfaContributionPercentage(period.Employer.EmployerType, source.Training),
                                        ApprenticeshipId = period.LearningId,
                                        PriceEpisodeIdentifier = BuildPriceEpisodeIdentifier(source.Training, pricePeriod.StartDate)
                                    }
                                }
                        }
                        );
                    }
                }
            }

            return shortCourseEarnings;
        }
    }
}
