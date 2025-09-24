using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace Proyecto_prueba.test.PageObjectPatten.PageObjects.HomePage
{
    public class FruitWebElement
    {
        private readonly IWebElement fruitWebElement;
        public string Name=>fruitWebElement.FindElement(By.TagName("h2")).Text;
        public string Price => fruitWebElement.FindElement(By.TagName("p")).Text;
        public string Description => fruitWebElement.FindElements(By.TagName("p"))[1].Text;
        private IWebElement InputFieldQuality => fruitWebElement.FindElement(By.CssSelector("[id$='Quantity']"));

        private IWebElement ButtonAddToCart => fruitWebElement.FindElement(By.CssSelector("button"));

        public FruitWebElement(IWebElement fruitWebElement)
        {
            this.fruitWebElement = fruitWebElement;
        }

        public void ClickAddToCart() => ButtonAddToCart.Click();


        public FruitWebElement InputQuantity(int quantity)
        {
            InputFieldQuality.Clear();
            InputFieldQuality.SendKeys(quantity.ToString());
            
            return this;
        }
    }
}
