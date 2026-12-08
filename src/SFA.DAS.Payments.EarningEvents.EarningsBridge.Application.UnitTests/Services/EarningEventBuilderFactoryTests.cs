using FluentAssertions;
using SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.Services.Builders;
using SFA.DAS.Payments.EarningEvents.Messages.External;
using SFA.DAS.Payments.EarningEvents.Model;


namespace SFA.DAS.Payments.EarningEvents.EarningsBridge.Application.UnitTests.Services
{
    [TestFixture]
    public class EarningEventBuilderFactoryTests()
    {
        private Moq.AutoMock.AutoMocker mocker;

        [SetUp]
        public void Setup() 
        {
            mocker = new Moq.AutoMock.AutoMocker();
        }

        [Test]
        public void Creates_Crrect_Builder_For_Apprenticeships()
        {
            var factory = mocker.CreateInstance<EarningEventBuilderFactory>();
            var builder = factory.Create(Messages.External.CourseType.Apprenticeship);
            builder.Should().NotBeNull();
            builder.Should().BeAssignableTo<ApprenticeshipEarningEventBuilder>();
        }

        [Test]
        public void Creates_Crrect_Builder_For_Functional_Skills()
        {
            var factory = mocker.CreateInstance<EarningEventBuilderFactory>();
            var builder = factory.Create(Messages.External.CourseType.FunctionalSkill);
            builder.Should().NotBeNull();
            builder.Should().BeAssignableTo<FunctionalSkillEarningEventBuilder>();
        }

        [Test]
        public void Creates_Crrect_Builder_For_Short_Courses()
        {
            var factory = mocker.CreateInstance<EarningEventBuilderFactory>();
            var builder = factory.Create(Messages.External.CourseType.ShortCourse);
            builder.Should().NotBeNull();
            builder.Should().BeAssignableTo<ShortCourseEarningEventBuilder>();
        }
    }
}
