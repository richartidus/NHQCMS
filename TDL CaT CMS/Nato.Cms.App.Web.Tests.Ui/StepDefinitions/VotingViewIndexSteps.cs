using Microsoft.VisualStudio.TestTools.UnitTesting;
using TechTalk.SpecFlow;

namespace Nato.Cms.App.Web.Tests.Ui.StepDefinitions
{
    [Binding]
    public class VotingViewIndexSteps :BaseStepDefinitions
    {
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
            Assert.IsTrue(title.Equals("TDL CaT - NHQC3S CMS"));
        }

        [When(@"I click on the Voting Periods Link")]
        public void WhenIClickOnTheVotingPeriodsLink()
        {
            Click("Voting Information");
        }

        [Then(@"I should see the Voting index page")]
        public void ThenIShouldSeeTheVotingIndexPage()
        {
            var title = Driver.Title;
            Assert.IsTrue(title.Equals("Voting Information for TDL CaT - NHQC3S CMS"));
        }
    }
}
