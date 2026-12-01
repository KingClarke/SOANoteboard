using System.Drawing;

namespace SOANoteboard.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Color { get; set; }
        public List<TaskItem> Tasks { get; set; } = [];
    }
}
