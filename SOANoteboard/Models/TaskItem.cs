namespace SOANoteboard.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        public int? CategoryId { get; set; }
        public Nullable<Category>? Category { get; set; }
        public string? Name { get; set; }
        public bool IsComplete { get; set; }
        public DateTimeOffset? DueDate { get; set; }
    }
}
