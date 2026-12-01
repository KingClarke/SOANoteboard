namespace SOANoteboard.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string? OwnerId { get; set; }
        public User? Owner { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
