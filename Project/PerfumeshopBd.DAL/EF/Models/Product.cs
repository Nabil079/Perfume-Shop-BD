namespace Project.PerfumeshopBd.DAL.EF.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Brand { get; set; } = string.Empty;

        public int? SellerId { get; set; }   // Foreign key to User (Seller)
        public User? Seller { get; set; }
    }
}
