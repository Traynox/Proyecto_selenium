using System.Globalization;
using OpenQA.Selenium;
using Proyecto_prueba.test.PageObjectPatten.Models;
using Proyecto_prueba.test.PageObjectPatten.PageObjects.HomePage;

namespace Proyecto_prueba.test.PageObjectPatten.Helpers
{
    public static class FruitHelper
    {

        public static IList<FruitWebElement> Parse(IList<IWebElement> fruits)
        {
            return fruits.Select(fruit => new FruitWebElement(fruit)).ToList();
        }

        public static IList<Fruit> Parse(IList<FruitWebElement> fruits)
        {
            return fruits.Select(fruit => Parse(fruit)).ToList();
        }

        public static Fruit Parse(FruitWebElement element)
        {
            
            var price = decimal.Parse(element.Price.Split(' ')[0], CultureInfo.InvariantCulture);

            return new Fruit(element.Name, price,element.Description);
        }
    }
}
