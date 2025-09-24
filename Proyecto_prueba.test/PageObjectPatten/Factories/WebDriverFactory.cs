using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace Proyecto_prueba.test.PageObjectPatten.Factories
{
    public static class WebDriverFactory
    {
        public static IWebDriver GetWebDriver(string browserName)
        {
            switch(browserName) {

                case "edge": 
                    return new EdgeDriver();
                case "chrome": 
                    return new ChromeDriver();
                case "firefox":
                    return new FirefoxDriver();
                    default:
                    throw new NotSupportedException($"The browser {browserName} is not supported.");
            
            }
        }
    }
}
