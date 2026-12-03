using Friends.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Friends.Api.DataAccess.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.HasKey(member => member.Id);

        builder.Property(member => member.Name).HasMaxLength(100);
        builder.Property(member => member.ImageUrl).HasMaxLength(500);
        builder.Property(member => member.Description).HasMaxLength(500);
        builder.Property(member => member.City).HasMaxLength(100);
        builder.Property(member => member.Country).HasMaxLength(100);
    }
}
