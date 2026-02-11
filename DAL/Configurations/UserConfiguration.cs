using DAL.Helpers;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("tbl_Users");

        builder.HasMany(u => u.CreatedLists)
            .WithOne(l => l.Owner)
            .HasForeignKey(l => l.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(u => u.AvailableLists)
            .WithOne(ul => ul.User)
            .HasForeignKey(ul => ul.UserId);

        builder.HasData(DataSeedingHelper.GetUsers());
    }
}