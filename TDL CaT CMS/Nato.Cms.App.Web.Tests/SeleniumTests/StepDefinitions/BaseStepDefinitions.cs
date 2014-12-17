using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Nato.Cms.App.Web.Tests.SeleniumTests.StepDefinitions
{
    public class BaseStepDefinitions
    {
        internal static IWebDriver Driver;
        private const string Homepage = "http://localhost:50869";
        private const string UserName = "MaddersonJ01";
        private const string PassWord = "B0rw3ll!";

        public static void NavigateTo()
        {
            Driver.Navigate().GoToUrl(Homepage);
        }

        public static void LogIn()
        {
            var userName = Driver.FindElement(By.Id("UserName"));
            var passWord = Driver.FindElement(By.Id("Password"));

            userName.SendKeys(UserName);
            passWord.SendKeys(PassWord);

            passWord.Submit();
        }

        public static void LogOut()
        {
            Click("MaddersonJ01");
            Click("Log Out");
        }

        public static void Click(string element)
        {
            var clickee = Driver.FindElement(By.LinkText(element));
            clickee.Click();
        }

        public static void SelectDropDown(string selectId, int optionId)
        {
            var select = new SelectElement(Driver.FindElement(By.Id(selectId)));
            select.SelectByIndex(optionId);
        }
    }
}
