using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using SFA.DAS.Payments.EarningEvents.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping
{
    public interface IReceivedEarningsMapper
    {
        void Map(CalculateGrowthAndSkillsPayments source, ReceivedEarning destination);
        CalculateGrowthAndSkillsPayments Map(ReceivedEarning source);
    }

    public class ReceivedEarningsMapper : IReceivedEarningsMapper
    {
        public void Map(CalculateGrowthAndSkillsPayments source, ReceivedEarning destination)
        {
            destination ??= new ReceivedEarning();

            destination.EarningsId = source.EarningsId;
            destination.UKPRN = source.UKPRN;
            destination.LearnerUln = source.Learner.ULN;
            destination.LearnerReference = source.Learner.Reference;
            destination.LearnerKey = source.Learner.LearnerKey;
            destination.CourseType = source.Training.CourseType.ToModelCourseType();
            destination.LearningKey = source.Training.LearningKey;
            destination.LearningType = source.Training.LearningType.ToModelLearningType();
            destination.CourseCode = source.Training.CourseCode;
            destination.CourseReference = source.Training.CourseReference;
            destination.StartDate = source.Training.StartDate;
            destination.EndAcademicYear = source.Earnings?.OrderByDescending(e => e.AcademicYear).FirstOrDefault()?.AcademicYear;
            destination.Payload = System.Text.Json.JsonSerializer.Serialize(source);
        }

        public CalculateGrowthAndSkillsPayments Map(ReceivedEarning source)
        {
            return System.Text.Json.JsonSerializer.Deserialize<CalculateGrowthAndSkillsPayments>(source.Payload) ?? throw new InvalidOperationException($"Invalid payload for received earnings '{source.EarningsId}'");
        }
    }
}
