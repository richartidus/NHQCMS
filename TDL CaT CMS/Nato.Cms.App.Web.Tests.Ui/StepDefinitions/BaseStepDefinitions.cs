using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Nato.Cms.App.Web.Tests.Ui.StepDefinitions
{
    public class BaseStepDefinitions
    {
        internal static IWebDriver Driver;
        private const string Homepage = "http://localhost:50869";

        public static void NavigateTo()
        {
            Driver.Navigate().GoToUrl(Homepage);
        }

        public static void LogIn(string user, string pass)
        {
            var userName = Driver.FindElement(By.Id("UserName"));
            var passWord = Driver.FindElement(By.Id("Password"));

            userName.SendKeys(user);
            passWord.SendKeys(pass);

            passWord.Submit();
        }

        public static void LogOut()
        {
            string text = Driver.FindElement(By.ClassName("username-toggle")).Text;
            Click(text);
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
