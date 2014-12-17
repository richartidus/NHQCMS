using System;
using System.Threading;
using Nato.Cms.App.Web.Tests.SeleniumTests.StepDefinitions;
using OpenQA.Selenium.Firefox;
using TechTalk.SpecFlow;

namespace Nato.Cms.App.Web.Tests.SeleniumTests
{
    [Binding]
    public class Events :BaseStepDefinitions
    {
        // For additional details on SpecFlow hooks see http://go.specflow.org/doc-hooks

        [BeforeFeature()]
        public static void Setup()
        {
            Driver = new FirefoxDriver();
        }

        [AfterScenario]
        public void GoToHomePage()
        {
            Thread.Sleep(TimeSpan.FromSeconds(1)); // between scenarios can be problematic when running too fast
            LogOut();
        }

        [AfterFeature()]
        public static void TearDown()
        {
            if (Driver != null)
            {
                Driver.Quit();
            }
        }
    }
}
