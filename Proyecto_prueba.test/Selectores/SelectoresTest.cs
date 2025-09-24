using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;

namespace Proyecto_prueba.test.Selectores
{
    
    public class SelectoresTest
    {
       IWebDriver driver;
        [SetUp]
        public void SetupTest()
        {
            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
            driver.Url= "https://curso.testautomation.es";
        }

        [TearDown]
        public void TearDown() {
            driver.Quit();
            driver.Dispose();
        }

        [Test]
        public void GetEachOfTheElements() {

            driver.FindElement(By.Id("SelectorsWeb")).Click();
            driver.FindElement(By.Id("myId")).Text.Should().Be("Element 1");
            driver.FindElement(By.ClassName("className")).Text.Should().Be("Element 2");

            driver.FindElements(By.Id("myId"))[1].Text.Should().Be("Element 3");

            var elements = driver.FindElement(By.Name("elements"));
            elements.FindElement(By.Id("myId")).Text.Should().Be("Element 3");
            driver.FindElement(By.CssSelector("[name='elements'] #myId")).Text.Should().Be("Element 3");
            driver.FindElement(By.Name("myName")).Text.Should().Be("Element 4");
            driver.FindElement(By.CssSelector("div[style='color:magenta']")).Text.Should().Be("Element 5");
            driver.FindElement(By.CssSelector("[autotestid='Element6']")).Text.Should().Be("Element 6");

            var divElements = driver.FindElements(By.CssSelector("[name='elements'] div"));

            divElements[5].Text.Should().Be("Element 7");
            divElements[6].Text.Should().Be("Element 8");

            var homebuttons = driver.FindElements(By.CssSelector("[name='refs'] div > a"));

            homebuttons[0].Text.Should().Be("Home1");
            homebuttons[1].Text.Should().Be("Home2");

            //Segunda forma de hacerlo
            var refsSection = driver.FindElement(By.Name("refs"));
            homebuttons = refsSection.FindElements(By.PartialLinkText("Home"));
            homebuttons[0].Text.Should().Be("Home1");
            homebuttons[1].Text.Should().Be("Home2");

            //casos muy extranos para obtener los elementos de esta manera
            var home1 = homebuttons[0];
            var button2 = driver.FindElement(RelativeBy.WithLocator(By.CssSelector("button")).RightOf(home1));
            button2.Text.Should().Be("Click me 2");

            var inactiveUserTable = driver.FindElements(By.ClassName("styled-table"))[1];
            var inactiveUsers = driver.FindElements(By.CssSelector("tbody tr"));
            Console.WriteLine(inactiveUsers[1].Text);

        }
    }
}
