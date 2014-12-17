using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Firefox;
using TechTalk.SpecFlow;

namespace Nato.Cms.App.Web.Tests.SeleniumTests.StepDefinitions
{
    [Binding]
    public class VotingViewIndexSteps :BaseStepDefinitions
    {

        [BeforeScenario()]
        public void Setup()
        {
            Driver=new FirefoxDriver();
        }

        [AfterScenario()]
        public void TearDown()
        {
            Driver.Quit();
        }

        [Given(@"I am at the CMS Homepage")]
        public void GivenIAmAtTheCMSHomepage()
        {
            NavigateTo();
            var title = Driver.Title;
            Assert.IsTrue(title.Equals("Log In"));
            LogIn();
            title = Driver.Title;
            Assert.IsTrue(title.Equals("Home Page"));
        }

        [When(@"I click on the TDL CaT Link")]
        public void WhenIClickOnTheTDLCaTLink()
        {
            Click("My Groups");
            Click("TDL CaT");
        }

        [Then(@"I should see the Management Options")]
        public void ThenIShouldSeeTheManagementOptions()
        {
            var title = Driver.Title;
            Assert.IsTrue(title.Equals("TDL CaT Management"));
        }

        [When(@"I click on the Voting Periods Link")]
        public void WhenIClickOnTheVotingPeriodsLink()
        {
            Click("Voting Periods");
        }

        [Then(@"I should see the Voting index page")]
        public void ThenIShouldSeeTheVotingIndexPage()
        {
            var title = Driver.Title;
            Assert.IsTrue(title.Equals("Voting Management Index for TDL CaT"));
        }
    }
}
