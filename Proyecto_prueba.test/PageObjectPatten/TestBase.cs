using Microsoft.Extensions.Configuration;
using Proyecto_prueba.test.PageObjectPatten.Models;

namespace Proyecto_prueba.test.PageObjectPatten
{

    [Parallelizable(ParallelScope.All)]// ejecutar test en paralelo
    public class TestBase
    {
        public static TestSettings TestSettings { get; set; }
        
        [OneTimeSetUp]        
        public void OneTimeSetUp() {
            
            TestSettings = new TestSettings();
            var settings = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", false, true)
                .Build();

            var automationSettings = settings.GetSection("AutomationSettings");

            automationSettings.Bind(TestSettings);

        }
    }
}
