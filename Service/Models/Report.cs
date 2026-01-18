namespace Service.Models
{
    public class Report
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int StatusId { get; set; }
        public Status Status { get; set; }

        public DateTime OpenDate { get; set; }
        public DateTime? CloseDate { get; set; }

        public string Description { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }
    }
}
