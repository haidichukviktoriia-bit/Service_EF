namespace Service.Models
{
    public class Status
    {
        public int Id { get; set; }
        public string Label { get; set; }

        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}
