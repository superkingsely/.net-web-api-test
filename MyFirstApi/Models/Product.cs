namespace MyFirstApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }= string.Empty; // Fix
        public decimal Price { get; set; }
    }
}
