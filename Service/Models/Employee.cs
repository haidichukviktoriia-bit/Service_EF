namespace Service.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? Birthdate { get; set; }
        public int Age { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}
