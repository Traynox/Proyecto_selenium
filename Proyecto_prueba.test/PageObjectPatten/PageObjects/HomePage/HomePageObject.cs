using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using Proyecto_prueba.test.PageObjectPatten.Helpers;
using Proyecto_prueba.test.PageObjectPatten.Models;
using TestAutomation.Tests.PageObjectPattern.PageObjects.ContactUs;
using TestAutomation.Tests.PageObjectPattern.PageObjects.ShoppingCart;

namespace Proyecto_prueba.test.PageObjectPatten.PageObjects.HomePage
{
    public class HomePageObject
    {
        private readonly IWebDriver driver;

        public HomePageObject(IWebDriver driver)
        {
            this.driver = driver;
        }

        private List<IWebElement> DisplayedFruit => 
            driver.FindElements(By.ClassName("fruit")).Where(fruit => fruit.Displayed).ToList();
        
        private IWebElement ButtonContactUs => driver.FindElement(By.Id("openContactPopup"));
        private IWebElement ShoppingCartIcon => driver.FindElement(By.Id("cart-icon"));
        public PageBarWebElement PageNavegation()
        {
            return new PageBarWebElement(driver);
        }
        public SearchBarWebElement SearchBar()
        {
            return new SearchBarWebElement(driver);
        }
        public IList<FruitWebElement> DisplayedFruitWebElements()
        {
            return FruitHelper.Parse(DisplayedFruit);
        }

        public IList<Fruit> DisplayedFruitModels()
        {
            return FruitHelper.Parse(DisplayedFruitWebElements());
        }

        public bool IsShoppingCartIconNumberOfItems(int number)
        {
            //int.Parse(ShoppingCartIcon.Text);
            try
            {
                WaitHelper.WaitForCondition(() => int.Parse(ShoppingCartIcon.Text).Equals(number));
                return true;
            }
            catch
            {
                return false;
            }

        }
        
        public ShoppingCartPageObject ClickShoppingCartIcon()
        {
            ShoppingCartIcon.Click();
            return new ShoppingCartPageObject(driver);

        }
        public ContactUsPageObject ClickContactUs()
        {
            ButtonContactUs.Click();

            return new ContactUsPageObject(driver);
        }
    }
}
