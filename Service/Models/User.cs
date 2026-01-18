namespace Service.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; }
        public string Password { get; set; }
        public string? Name { get; set; }
        public DateTime? Birthdate { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }

        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}
