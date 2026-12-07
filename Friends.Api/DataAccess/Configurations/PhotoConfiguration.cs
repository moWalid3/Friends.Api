using Friends.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Friends.Api.DataAccess.Configurations;

public class PhotoConfiguration : IEntityTypeConfiguration<Photo>
{
    public void Configure(EntityTypeBuilder<Photo> builder)
    {
        builder.HasKey(photo => photo.Id);

        builder.Property(photo => photo.Url).HasMaxLength(500);
        builder.Property(photo => photo.PublicId).HasMaxLength(500);
    }
}
