namespace TestAutomation.Tests.PageObjectPattern.PageObjects.ShoppingCart
{
    using OpenQA.Selenium;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    public class ShoppingCartPageObject
    {
        private readonly IWebDriver driver;

        private IWebElement ButtonClose => driver.FindElement(By.Id("CloseCart"));

        private IWebElement TotalPrice => driver.FindElement(By.Id("totalPrice"));

        private List<IWebElement> CartItems => driver.FindElements(By.ClassName("cart-item")).ToList();

        public IEnumerable<CartItemWebElement> CartItemsWebElements => CartItems.Select(item => new CartItemWebElement(item));

        public ShoppingCartPageObject(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void ClickButtonClose() => ButtonClose.Click();

        public decimal GetTotalPrice() => decimal.Parse(TotalPrice.Text, new CultureInfo("en-US"));

        public decimal GetTotalPriceFromItems() => CartItemsWebElements.Sum(item => item.GetTotalPrice());
    }
}
