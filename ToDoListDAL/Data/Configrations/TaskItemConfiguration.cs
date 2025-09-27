using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoListDAL.Entities;

namespace ToDoListDAL.Data.Configurations
{
    public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.ToTable("TaskItems");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title).IsRequired().HasMaxLength(200);

            builder.HasOne(x => x.Week)
                   .WithMany(w => w.Tasks)
                   .HasForeignKey(x => x.WeekId);
        }
    }
}
