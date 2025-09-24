
namespace Proyecto_prueba.test.PageObjectPatten.Models
{
    public class Fruit
    {

        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public  int Quantity {  get; set; }
        public Fruit(string name, decimal price, string description)
        {
            Name = name;
            Price = price;
            Description = description;
        }
    }

}
