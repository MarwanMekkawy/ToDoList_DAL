using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDoListDAL.Entities;

namespace ToDoListDAL.Data.Configurations
{
    public class WeekConfiguration : IEntityTypeConfiguration<Week>
    {
        public void Configure(EntityTypeBuilder<Week> builder)
        {
            builder.ToTable("Weeks");
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.List)
                   .WithMany(l => l.Weeks)
                   .HasForeignKey(x => x.ListId);
        }
    }
}
