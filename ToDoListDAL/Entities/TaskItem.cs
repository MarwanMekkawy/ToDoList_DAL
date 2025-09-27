using ToDoListDAL.Entities;

namespace ToDoListDAL.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int EstimatedHours { get; set; }
        public string? Note { get; set; }
        public bool IsCompleted { get; set; }

        // FK
        public int WeekId { get; set; }
        public Week Week { get; set; } = null!;
    }
}
