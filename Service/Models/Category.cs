namespace Service.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}
