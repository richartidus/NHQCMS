using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using TechTalk.SpecFlow;

namespace Nato.Cms.App.Web.Tests.Ui.StepDefinitions
{
    [Binding]
    public class VotingViewResultsSteps : BaseStepDefinitions
    {

        [When(@"I click on the Voting Period Results Link")]
        public void WhenIClickOnTheVotingPeriodResultsLink()
        {
            Click("Voting Period Results");
        }

        [Then(@"I Should see the Results page with no results")]
        public void ThenIShouldSeeTheResultsPageWithNoResults()
        {
            var title = Driver.Title;
            Assert.IsTrue(title.Equals("Voting Results by Document for Group TDL CaT - NHQC3S CMS"));
        }

        [When(@"I select (.*) in the select box")]
        public void WhenISelectInTheSelectBox(int p0)
        {
            SelectDropDown("periods",p0);
        }

        [Then(@"I should see the results for that period")]
        public void ThenIShouldSeeTheResultsForThatPeriod()
        {
            Thread.Sleep(TimeSpan.FromSeconds(3));
            var throbber = Driver.FindElement(By.Id("waitingModal"));

            while (throbber.Displayed)
            {
                throbber = Driver.FindElement(By.Id("waitingModal"));
            }

            int reultsCount = Driver.FindElements(By.XPath("//div[@id='results']/table/tbody/tr")).Count;
            
            Assert.IsTrue(reultsCount>1);
        }
    }
}
