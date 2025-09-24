using System.Security.Cryptography.X509Certificates;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using Proyecto_prueba.test.PageObjectPatten.Factories;

namespace Proyecto_prueba.test.PageObjectPatten.Helpers
{
    public class UITestContext : IDisposable
    {
        public IWebDriver Driver { get; set; }

        public UITestContext()
        {

            Driver = WebDriverFactory.GetWebDriver(TestBase.TestSettings.Browser.ToLower());
            Driver.Manage().Window.Maximize();
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(TestBase.TestSettings.WaitTimeout);
            Driver.Url = "https://curso.testautomation.es/FruitVegetablesShopWeb/index.html";

        }

        public void Dispose()
        {
            Driver.Dispose();
        }
    }
}
