using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using TechTalk.SpecFlow;

namespace Nato.Cms.App.Web.Tests.Ui.StepDefinitions
{
    [Binding]
    public class Login :BaseStepDefinitions
    {
        [Given(@"I am at the Login Screen")]
        public void GivenIAmAtTheLoginScreen()
        {
            NavigateTo();
        }

        [Then(@"I Should see the (.*) Button")]
        public void ThenIShouldSeeTheButton(string p0)
        {
            var button = Driver.FindElement(By.XPath("//button[contains(.,'"+p0+"')]"));
            Assert.IsTrue(button!=null);
        }

        [When(@"I Enter my (.*) and (.*)")]
        public void WhenIEnterMyAnd(string p0, string p1)
        {
            LogIn(p0,p1);
        }

        [Then(@"I should see the Homepage (.*)")]
        public void ThenIShouldSeeTheHomepage(string p0)
        {
            string logout = Driver.FindElement(By.ClassName("username-toggle")).Text;

            Assert.AreEqual(logout,p0);
        }

    }
}
