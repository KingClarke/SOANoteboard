namespace SOANoteboard.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public string? DisplayName { get; set; }
        public string? PasswordHash { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public List<Project> Projects { get; set; } = new List<Project>();
    }
}
