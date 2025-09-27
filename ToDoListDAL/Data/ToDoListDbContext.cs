using Microsoft.EntityFrameworkCore;
using ToDoListDAL.Entities;

namespace ToDoListDAL.Data.Context
{
    public class ToDoListDbContext : DbContext
    {
        public ToDoListDbContext(DbContextOptions<ToDoListDbContext> options) : base(options) { }

        public DbSet<List> Lists { get; set; }
        public DbSet<Week> Weeks { get; set; }
        public DbSet<TaskItem> TaskItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ToDoListDbContext).Assembly);
        }
    }
}
