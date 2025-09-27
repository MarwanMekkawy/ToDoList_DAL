using ToDoListDAL.Entities;

namespace ToDoListDAL.Entities
{
    public class Week
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int ListId { get; set; }

        // Navigation
        public List List { get; set; }
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
