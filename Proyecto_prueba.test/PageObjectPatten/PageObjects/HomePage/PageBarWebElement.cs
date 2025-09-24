
using OpenQA.Selenium;

namespace Proyecto_prueba.test.PageObjectPatten.PageObjects.HomePage
{
    public class PageBarWebElement
    {
        private readonly IWebDriver driver;

        private IWebElement ButtonPage1 => driver.FindElement(By.Id("page1Button"));
        private IWebElement ButtonPage2 => driver.FindElement(By.Id("page2Button"));
        private IWebElement ButtonPage3 => driver.FindElement(By.Id("page3Button"));

        public PageBarWebElement(IWebDriver driver)
        {
            this.driver = driver;
        }

        public HomePageObject ClickButtonPage1()
        {
            ButtonPage1.Click();
            return new HomePageObject(driver);
        }
        public HomePageObject ClickButtonPage2()
        {
            ButtonPage2.Click();
            return new HomePageObject(driver);
        }
        public HomePageObject ClickButtonPage3()
        {
            ButtonPage3.Click();
            return new HomePageObject(driver);
        }
    }
}
