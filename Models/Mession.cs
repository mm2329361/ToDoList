namespace ToDoList.Models
{
    public class Mession
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DeadLine { get; set; }
        public string File { get; set; } = string.Empty;
    }
}
