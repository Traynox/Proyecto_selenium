namespace TestAutomation.Tests.PageObjectPattern.PageObjects.ShoppingCart
{
    using System.Globalization;
    using OpenQA.Selenium;

    public class CartItemWebElement
    {
        private readonly IWebElement element;

        private IWebElement ButtonRemove => element.FindElement(By.CssSelector("button"));

        private IWebElement InfoText => element.FindElement(By.CssSelector("span"));

        private IWebElement InputFieldQuantity => element.FindElement(By.CssSelector("input"));

        public CartItemWebElement(IWebElement element)
        {
            this.element = element;
        }

        public void ClickButtonRemove() => ButtonRemove.Click();

        public string GetText() => InfoText.Text;

        public void InputQuantity(int quantity)
        {
            InputFieldQuantity.Clear();
            InputFieldQuantity.SendKeys(quantity.ToString());
            InputFieldQuantity.SendKeys(Keys.Tab);
        }

        public int GetQuantity() => int.Parse(InputFieldQuantity.GetAttribute("value"));

        public decimal GetTotalPrice() => GetQuantity() * GetPrice();

        private decimal GetPrice()
        {
            var price = InfoText.Text.Split(" ")[1];
           
            return decimal.Parse(price.Replace(".", ","), new CultureInfo("es-ES"));
        }
    }
}

