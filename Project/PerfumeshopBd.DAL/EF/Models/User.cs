namespace Project.PerfumeshopBd.DAL.EF.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Role { get; set; }

        public required string Password { get; set; }

        public ICollection<Product>? Products { get; set; }
    }

}
