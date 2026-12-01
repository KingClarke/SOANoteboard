namespace SOANoteboard.Models
{
    public class Project
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public User? Owner { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public List<TaskItem> Tasks { get; set; } = [];
    }
}
