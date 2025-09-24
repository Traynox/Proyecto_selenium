namespace Proyecto_prueba.test.Inicio
{
    using System.Diagnostics;
    using FluentAssertions;
    using NUnit.Framework;
    using OpenQA.Selenium;
    using OpenQA.Selenium.Edge;

    [TestFixture]
    public class TestBasicos
    {

        private IWebDriver driver;

        [SetUp]
        public void SetUp() {

            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3);
            driver.Url = "https://curso.testautomation.es";

        }
        [TearDown]
        public void TearDown()
        {
            driver.Quit();// Cierra el navegador después de cada prueba
            driver.Dispose();// Limpia recursos adicionales
        }
        [Test]
        public void TestBasicWebPage()
        {
         
            var normalLoadWeb = driver.FindElement(By.Id("NormalWeb"));
            normalLoadWeb.Click();
            var titulo = driver.FindElement(By.CssSelector("h1"));
            titulo.Text.Should().Be("Normal load website");
        }

        [Test]
        public void TestSlowLoadWebPage() {
      
            var sloLoadWeb = driver.FindElement(By.Id("SlowLoadWeb"));
            sloLoadWeb.Click();
          
            var titulo = driver.FindElement(By.Id("title"));
            titulo.Text.Should().Be("Slow load website");

        }

        [Test]
        public void TestSlowLoadTextWebPage() {
           
            var sloLoadWeb = driver.FindElement(By.Id("SlowSpeedTextWeb"));
            sloLoadWeb.Click();
           
            var titulo = driver.FindElement(By.Id("title"));

            WaitForCondition(() => IsTextElement(titulo, "Slow load website"));
            
           // titulo.Text.Should().Be("Slow load website");

            }

        private bool IsTextElement(IWebElement element, string expectdText)
        {
            return element.Text.Equals(expectdText);
        }
        private void WaitForCondition(Func<bool>condition, int msTimeout = 4000)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            Exception? ex;
            do
            {
                try
                {
                    ex = null;
                    if (condition())
                    {
                        return;
                    }
                }catch(Exception e)
                {
                    ex= e;
                }
            }while (stopWatch.ElapsedMilliseconds < msTimeout);
            stopWatch.Stop();

            if (ex != null) { 
            throw new TimeoutException("Error executing the condition",ex);
            }
            throw new TimeoutException("Error the condition was false");
        }
       
    }
    }