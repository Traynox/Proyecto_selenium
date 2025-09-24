using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace Proyecto_prueba.test.PageObjectPatten.PageObjects.HomePage
{
    public class SearchBarWebElement
    {
        private readonly IWebDriver driver;

        public SearchBarWebElement(IWebDriver driver)
        {
            this.driver = driver;
        }

        private IWebElement InputSearchProduct => driver.FindElement(By.Id("product-search"));
        private IWebElement ButtonSearch => driver.FindElement(By.Id("search-button"));
      
        public SearchBarWebElement InputSearch(string termToSearch)
        {
            InputSearchProduct.Clear();
            InputSearchProduct.SendKeys(termToSearch);
            
            return this;
        }
         
        public HomePageObject ClickSearch()
        {
            ButtonSearch.Click();
            return new HomePageObject(driver);
        }

        public HomePageObject ClickEnter()
        {
            new Actions(driver)
                .SendKeys(Keys.Enter)
                .Perform();

            return new HomePageObject(driver);

        }
    }
}