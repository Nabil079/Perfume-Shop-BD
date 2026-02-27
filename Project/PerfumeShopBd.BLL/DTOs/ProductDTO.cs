namespace PerfumeshopBd.BLL.DTOs
{
    public class ProductDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Brand { get; set; }
        public decimal Price { get; set; }
        public required string Description { get; set; }
        public int SellerId { get; set; }
    }
}
