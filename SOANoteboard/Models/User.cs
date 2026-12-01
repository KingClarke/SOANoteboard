namespace SOANoteboard.Models
{
    public class User
    {
        public long Id { get; set; }
        public string? Email { get; set; }
        public string? DisplayName { get; set; }
        public string? PasswordHash { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
