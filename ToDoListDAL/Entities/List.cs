using ToDoListDAL.Entities;

namespace ToDoListDAL.Entities
{
    public class List
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        // Navigation
        public ICollection<Week> Weeks { get; set; } = new List<Week>();
    }
}
