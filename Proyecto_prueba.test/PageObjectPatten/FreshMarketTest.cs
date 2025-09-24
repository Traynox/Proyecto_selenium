using System.Globalization;
using FluentAssertions;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using Proyecto_prueba.test.PageObjectPatten.Helpers;
using Proyecto_prueba.test.PageObjectPatten.Models;
using Proyecto_prueba.test.PageObjectPatten.PageObjects.HomePage;

namespace Proyecto_prueba.test.PageObjectPatten
{

      public class FreshMarketTest : TestBase
    {
     
        [Test]
        public void VerifyThatFruitsAreCorrectlyDisplayed()
        {
            using UITestContext uiTestContext = new UITestContext();
       
                var driver = uiTestContext.Driver;

                var expectedFruits = new List<Fruit>
                {
                    new Fruit("Apple", 2.50m, "Crispy and delicious apples from the orchard."),
                    new Fruit("Banana", 1.00m, "Sweet and ripe bananas for a healthy snack."),
                    new Fruit("Orange", 1.50m, "Fresh and juicy oranges for a Vitamin C boost."),
                    new Fruit("Pear", 2.00m, "Sweet and juicy pears for a delightful taste."),
                    new Fruit("Strawberry", 3.00m, "Red and juicy strawberries for a sweet treat."),
                    new Fruit("Carrot", 1.20m, "Fresh and crunchy carrots for a healthy snack."),
                    new Fruit("Grape", 2.80m, "Sweet and delicious grapes for a refreshing taste."),
                    new Fruit("Watermelon", 0.80m, "Juicy and refreshing watermelon for hot days."),
                    new Fruit("Cherry", 2.70m, "Sweet and vibrant cherries for a delightful taste."),
                    new Fruit("Pumpkin", 1.80m, "Fresh and hearty pumpkin for a variety of recipes."),
                    new Fruit("Broccoli", 1.80m, "Fresh and nutritious broccoli for a healthy diet."),
                    new Fruit("Pineapple", 3.00m, "Sweet and tropical pineapples for a refreshing snack."),
                    new Fruit("Cucumber", 0.80m, "Crisp and refreshing cucumbers for salads and snacks."),
                    new Fruit("Potato", 1.20m, "Versatile and delicious potatoes for various dishes."),
                    new Fruit("Lemon", 2.00m, "Zesty and tangy lemons for cooking and beverages."),
                    new Fruit("Onion", 1.50m, "Flavorful and aromatic onions for cooking."),
                    new Fruit("Peach", 2.20m, "Sweet and juicy peaches for a delightful summer treat."),
                    new Fruit("Cabbage", 1.30m, "Crisp and crunchy cabbage for salads and coleslaw."),
                    new Fruit("Grapefruit", 2.40m, "Tangy and refreshing grapefruits for a healthy start."),
                    new Fruit("Kiwi", 3.20m, "Green and tangy kiwis for a tropical twist."),
                    new Fruit("Tomato", 1.60m, "Plump and juicy tomatoes for salads and sauces."),
                    new Fruit("Cantaloupe", 1.90m, "Sweet and aromatic cantaloupes for a refreshing treat."),
                    new Fruit("Avocado", 2.80m, "Creamy and nutritious avocados for salads and guacamole."),
                    new Fruit("Mango", 2.70m, "Exotic and sweet mangoes for a tropical delight."),
                    new Fruit("Raspberry", 3.50m, "Delicate and flavorful raspberries for desserts and snacking."),
                    new Fruit("Pomegranate", 4.00m, "Juicy and antioxidant-rich pomegranates for health-conscious individuals."),
                    new Fruit("Blackberry", 2.80m, "Sweet and juicy blackberries for desserts and smoothies."),
                    new Fruit("Cranberry", 3.20m, "Tart and antioxidant-packed cranberries for holiday dishes."),

                };

                var result = new List<Fruit>();
                var homePage = new HomePageObject(driver);
                result.AddRange(homePage.DisplayedFruitModels());
                result.AddRange(homePage.PageNavegation().ClickButtonPage2().DisplayedFruitModels());
                result.AddRange(homePage.PageNavegation().ClickButtonPage3().DisplayedFruitModels());

                result.Should().BeEquivalentTo(expectedFruits);

        }

        [Test]
        public void SearchTests()
        {
            using UITestContext uiTestContext = new UITestContext();
            var driver = uiTestContext.Driver;
            var homePage = new HomePageObject(driver);

            var foundFruits = homePage.SearchBar()
                .InputSearch("app")
                .ClickSearch()
                .DisplayedFruitModels();

            foundFruits.Count.Should().Be(2);

            var foundFruitsName = foundFruits.Select(fruit => fruit.Name).ToList();
            var expectedFruitsNames = new[] { "Pineapple", "Apple" };

            homePage.SearchBar()
           .InputSearch(string.Empty)
           .ClickSearch()
           .DisplayedFruitModels()
           .Count.Should().Be(12);


            foundFruitsName.Should().BeEquivalentTo(expectedFruitsNames);

            foundFruits = homePage.SearchBar()
                .InputSearch("ape")
                .ClickSearch()
                .DisplayedFruitModels();

            foundFruits.Count.Should().Be(2);

            foundFruitsName = foundFruits.Select(fruit => fruit.Name).ToList();
            expectedFruitsNames = new[] { "Grape", "Grapefruit" };

            foundFruitsName.Should().BeEquivalentTo(expectedFruitsNames);

        }

        [Test]
        public void ShoppingCarTests()
        {
            using UITestContext uiTestContext = new UITestContext();
            var driver = uiTestContext.Driver;
            var homePage = new HomePageObject(driver);
            homePage.IsShoppingCartIconNumberOfItems(0).Should().BeTrue();

            var expectedFruitsInChart = new List<Fruit>();

            // homePage.DisplayedFruitWebElements() como parametro es para resetear cada vez la instancia y tener los elementos mas nuevos
            expectedFruitsInChart.Add(AddItemToCart(homePage.DisplayedFruitWebElements(), "Apple",10));
                expectedFruitsInChart.Add(AddItemToCart(homePage.DisplayedFruitWebElements(), "Banana", 6));
                
                homePage.PageNavegation().ClickButtonPage2();
                expectedFruitsInChart.Add(AddItemToCart(homePage.DisplayedFruitWebElements(), "Avocado", 5));

                homePage.PageNavegation().ClickButtonPage3();
                expectedFruitsInChart.Add(AddItemToCart(homePage.DisplayedFruitWebElements(), "Pomegranate", 1));

           //expectedFruitsInChart.Add(expectedFruit);

            homePage.IsShoppingCartIconNumberOfItems(4).Should().BeTrue();

            var cart = homePage.ClickShoppingCartIcon();

            cart.CartItemsWebElements.Count().Should().Be(4);
            var items = () => cart.CartItemsWebElements;

            for (int i = 0; i < 4; i++)
            {
                var fruit = expectedFruitsInChart[i];

                //formatea el precio y cambia el "," por "." para realizar la comparacion
                string formatoPrice = fruit.Price.ToString("F2", CultureInfo.InvariantCulture).Replace(',', '.');
                items().ElementAt(i).GetText().Should().Be($"{fruit.Name} {formatoPrice} €/Kg");
                fruit.Quantity.Should().Be(items().ElementAt(i).GetQuantity());
            }

            cart.GetTotalPrice().Should().Be(cart.GetTotalPriceFromItems());
            items().ElementAt(3).ClickButtonRemove();
            homePage.IsShoppingCartIconNumberOfItems(3).Should().BeTrue();
            items().ElementAt(1).InputQuantity(3);

            cart.GetTotalPrice().Should().Be(cart.GetTotalPriceFromItems());

            cart.ClickButtonClose();

        }

        private Fruit AddItemToCart(IList<FruitWebElement> displayedFruits, string fruitName, int quantity)
        {
            var fruitWebElement = displayedFruits.Single(fruit => fruit.Name.Equals(fruitName));
            fruitWebElement
                .InputQuantity(quantity)
                .ClickAddToCart();

            var fruitModel = FruitHelper.Parse(fruitWebElement);
            fruitModel.Quantity = quantity;

            return fruitModel;
        }


        [Test]
        public void ContactUsTest()
        {
            using UITestContext uiTestContext = new UITestContext();
            var driver = uiTestContext.Driver;
            var homePage = new HomePageObject(driver);
            var contactUsForm = homePage.ClickContactUs();

            contactUsForm.ClickSubmit();

            contactUsForm.GetDisplayedTitleErrorMessage().Should().Be("Please enter a title");
            contactUsForm.GetDisplayedEmailErrorMessage().Should().Be("Please enter a valid email address");
            contactUsForm.GetDisplayedTextErrorMessage().Should().Be("Please enter a message");

            contactUsForm.GetCategoryOptions().Should().BeEquivalentTo(new[] { "Search Information", "Career query", "Fruit enquiry", "Improvements", "Other" });

            contactUsForm
                .InputTextContactTitle("Jose")
                .InputTextContactEmail("info@testautomation.es")
                .SelectCategory("Career query")
                .InputTextContactMessage("This is my message")
                .ClickSubmit();

            var alert = driver.SwitchTo().Alert();

            alert.Text.Should().Be("Form submitted successfully!");

            alert.Accept();
        }
    }
}
