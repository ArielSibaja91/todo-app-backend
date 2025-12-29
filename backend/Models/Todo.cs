namespace backend.Models
{
    public class Todo
    {
        public int Id { get; set; } = 0;
        public string Title { get; set; } = string.Empty;
        public bool isCompleted { get; set; } = false;
    }
}
