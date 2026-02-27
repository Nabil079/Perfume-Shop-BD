namespace PerfumeshopBd.BLL.DTOs
{
    public class UserDTO
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public string Password { get; set; }

        public required string Role { get; set; }
    }
}
