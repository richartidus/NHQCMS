using OpenQA.Selenium;

namespace Nato.Cms.App.Web.Tests.SeleniumTests.StepDefinitions
{
    public class BaseStepDefinitions
    {
        protected IWebDriver Driver;
        private const string Homepage = "http://localhost:50869";
        private const string UserName = "MaddersonJ01";
        private const string PassWord = "B0rw3ll!";

        public void NavigateTo()
        {
            Driver.Navigate().GoToUrl(Homepage);
        }

        public void LogIn()
        {
            var userName = Driver.FindElement(By.Id("UserName"));
            var passWord = Driver.FindElement(By.Id("Password"));

            userName.SendKeys(UserName);
            passWord.SendKeys(PassWord);

            passWord.Submit();
        }

        public void Click(string element)
        {
            var clickee = Driver.FindElement(By.LinkText(element));
            clickee.Click();
        }
    }
}
