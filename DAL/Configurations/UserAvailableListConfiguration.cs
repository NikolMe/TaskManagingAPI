using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Configurations;

public class UserAvailableListConfiguration : IEntityTypeConfiguration<UserAvailableList>
{
    public void Configure(EntityTypeBuilder<UserAvailableList> builder)
    {
        builder.ToTable("tbl_UserAvailableLists");
        builder.HasKey(ul => new { ul.UserId, ul.ListId });

        builder.HasOne(ul => ul.User)
            .WithMany(u => u.AvailableLists)
            .HasForeignKey(ul => ul.UserId);

        builder.HasOne(ul => ul.List)
            .WithMany(t => t.AuthorizedUsers)
            .HasForeignKey(ul => ul.ListId);

        builder.Ignore(t => t.Id);
    }
}