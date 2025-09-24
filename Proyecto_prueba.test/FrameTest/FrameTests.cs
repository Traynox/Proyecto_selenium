using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium;

namespace Proyecto_prueba.test.FrameTest
{
    public class FrameTests
    {

        IWebDriver driver;
        [SetUp]
        public void SetupTest()
        {
            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
            driver.Url = "https://curso.testautomation.es";
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
            driver.Dispose();
        }

        [Test]
        public void FrameTest()
        {

            driver.FindElement(By.Id("DifferentFrames")).Click();
            driver.FindElement(By.CssSelector("button")).Click();

            driver.SwitchTo().Frame(0);
            var webElementLeft = driver.FindElement(By.CssSelector("h2")).Text;

            driver.SwitchTo().DefaultContent();

            driver.SwitchTo().Frame(1);
            var webElementRight = driver.FindElement(By.CssSelector("h2")).Text;
        }
    }
}
