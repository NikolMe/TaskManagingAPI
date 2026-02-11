using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configurations;

public class TodoListConfiguration : IEntityTypeConfiguration<TodoList>
{
    public void Configure(EntityTypeBuilder<TodoList> builder)
    {
        builder.ToTable("tbl_TodoLists");

        builder.HasOne(t => t.Owner)
            .WithMany(u => u.CreatedLists)
            .HasForeignKey(t => t.OwnerId);

        builder.HasMany(t => t.Tasks)
            .WithOne()
            .HasForeignKey(t => t.ListId);

        builder
            .Property(e => e.CreatedAt)
            .HasDefaultValueSql("NOW()");
    }
}