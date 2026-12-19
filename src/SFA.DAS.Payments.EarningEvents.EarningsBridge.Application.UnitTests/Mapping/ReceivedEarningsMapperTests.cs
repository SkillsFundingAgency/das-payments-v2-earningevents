using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Mapping;
using SFA.DAS.Payments.EarningEvents.Messages.External.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using NUnit.Framework;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Model;

namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.UnitTests.Mapping
{
    [TestFixture]
    public class ReceivedEarningsMapperTests
    {
        CalculateGrowthAndSkillsPayments source;
        ReceivedEarning destination;

        [SetUp]
        public void SetUp()
        {
            source = new CalculateGrowthAndSkillsPayments{
                EarningsId = Guid.NewGuid(),
                UKPRN = 12345678,
                Learner = new Learner
                {
                    LearnerKey = Guid.NewGuid(),
                    Reference = "ref1234",
                    ULN = 1234567
                }, 
                Training = new Training 
                {
                    LearningKey = Guid.NewGuid(),
                    StartDate = DateTime.Now,
                    CourseReference = "CourseReference",
                    CourseCode = "code-123",
                    CourseType = Messages.External.CourseType.Apprenticeship,
                    LearningType = Messages.External.LearningType.Apprenticeship,
                },
                Earnings = new List<Earnings>()
            };
            destination = new ReceivedEarning();
        }

        [Test]
        public void Maps_EarningsId()
        {
            // Arrange
            
            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.EarningsId.Should().Be(source.EarningsId);
        }

        [Test]
        public void Maps_UKPRN()
        {
            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.UKPRN.Should().Be(source.UKPRN);
        }

        [Test]
        public void Maps_LearnerUln()
        {
            // Arrange
            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.LearnerUln.Should().Be(source.Learner.ULN);
        }

        [Test]
        public void Maps_LearnerReference()
        {
            // Arrange
            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.LearnerReference.Should().Be(source.Learner.Reference);
        }

        [Test]
        public void Maps_LearnerKey()
        {
            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.LearnerKey.Should().Be(source.Learner.LearnerKey);
        }

        [TestCase(Messages.External.CourseType.Apprenticeship)]
        [TestCase(Messages.External.CourseType.FunctionalSkill)]
        [TestCase(Messages.External.CourseType.ShortCourse)]
        public void Maps_CourseType(Messages.External.CourseType courseType)
        {
            // Arrange
            source.Training.CourseType = courseType;
            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.CourseType.Should().Be(source.Training.CourseType.ToModelCourseType());
        }

        [Test]
        public void Maps_LearningKey()
        {
            // Arrange

            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.LearningKey.Should().Be(source.Training.LearningKey);
        }

        [TestCase(Messages.External.LearningType.Apprenticeship)]
        [TestCase(Messages.External.LearningType.FoundationApprenticeship)]
        [TestCase(Messages.External.LearningType.MathsAndEnglish)]
        [TestCase(Messages.External.LearningType.ApprenticeshipUnit)]
        public void maps_LearningType(Messages.External.LearningType learningType)
        {
            // Arrange
            source.Training.LearningType = learningType;
            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.LearningType.Should().Be(source.Training.LearningType.ToModelLearningType());
        }

        [Test]
        public void Maps_CourseCode()
        {

            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.CourseCode.Should().Be(source.Training.CourseCode);
        }

        [Test]
        public void Maps_CourseReference()
        {

            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.CourseReference.Should().Be(source.Training.CourseReference);
        }

        [Test]
        public void Maps_StartDate()
        {
            // Arrange

            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.StartDate.Should().Be(source.Training.StartDate);
        }

        [Test]
        public void Maps_End_AcademicYear()
        {
            // Arrange
            source.Earnings = new List<Earnings> 
            { 
                new Earnings
                {
                    AcademicYear = 2627,
                    PricePeriods = new List<PricePeriod>()
                },
                new Earnings
                {
                    AcademicYear = 2526,
                    PricePeriods = new List<PricePeriod>()
                },
                new Earnings
                {
                    AcademicYear = 2425,
                    PricePeriods = new List<PricePeriod>()
                },
            };
            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.EndAcademicYear.Should().Be(2627);
        }

        [Test]
        public void Maps_Empty_Earnings_To_Null_End_AcademicYear()
        {
            // Arrange
            source.Earnings = new List<Earnings>();
            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.EndAcademicYear.Should().BeNull();
        }

        [Test]
        public void Maps_Null_End_AcademicYear()
        {
            // Arrange
            source.Earnings = null;
            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.EndAcademicYear.Should().BeNull();
        }

        [Test]
        public void Map_Should_Map_Payload()
        {
            // Arrange
             source = new CalculateGrowthAndSkillsPayments
            {
                EarningsId = Guid.NewGuid(),
                UKPRN = 12345678,
                Learner = new Learner
                {
                    ULN = 1234567890,
                    Reference = "LearnerRef",
                    LearnerKey = Guid.NewGuid()
                },
                Training = new Training
                {
                    CourseType = Messages.External.CourseType.Apprenticeship,
                    LearningKey = Guid.NewGuid(),
                    LearningType = Messages.External.LearningType.FoundationApprenticeship,
                    CourseCode = "123456",
                    CourseReference = "CourseReference",
                    StartDate = DateTime.UtcNow
                }
            };
            var json = System.Text.Json.JsonSerializer.Serialize(source);

            var mapper = new ReceivedEarningsMapper();
            // Act
            mapper.Map(source, destination);
            // Assert
            destination.Payload.Should().Be(json);
        }

        [Test]
        public void Maps_CalculateGrowthAndSkillsPayments() 
        {
            // Arrange
            source = new CalculateGrowthAndSkillsPayments
            {
                EarningsId = Guid.NewGuid(),
                UKPRN = 12345678,
                Learner = new Learner
                {
                    ULN = 1234567890,
                    Reference = "LearnerRef",
                    LearnerKey = Guid.NewGuid()
                },
                Training = new Training
                {
                    CourseType = Messages.External.CourseType.Apprenticeship,
                    LearningKey = Guid.NewGuid(),
                    LearningType = Messages.External.LearningType.FoundationApprenticeship,
                    CourseCode = "123456",
                    CourseReference = "CourseReference",
                    StartDate = DateTime.UtcNow
                }
            };
            var json = System.Text.Json.JsonSerializer.Serialize(source);
            var earnings = new ReceivedEarning { EarningsId = source.EarningsId, Payload = json };
            var mapper = new ReceivedEarningsMapper();
            // Act
            var message = mapper.Map(earnings);
            // Assert
            message.Should().NotBeNull();
            message.EarningsId.Should().Be(source.EarningsId);
            message.UKPRN.Should().Be(source.UKPRN);
            message.Training.LearningType.Should().Be(source.Training.LearningType);
            message.Training.LearningKey.Should().Be(source.Training.LearningKey);
            message.Training.StartDate.Should().Be(source.Training.StartDate);
            message.Training.TrainingStatus.Should().Be(source.Training.TrainingStatus);
            message.Training.CourseCode.Should().Be(source.Training.CourseCode);
            message.Training.CourseType.Should().Be(source.Training.CourseType);    
            message.Training.CourseReference.Should().Be(source.Training.CourseReference);
            message.Learner.ULN.Should().Be(source.Learner.ULN);
            message.Learner.LearnerKey.Should().Be(source.Learner.LearnerKey);
        }
    }
}
