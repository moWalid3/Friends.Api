using Friends.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Friends.Api.DataAccess.Configurations;

public class MemberLikeConfiguration : IEntityTypeConfiguration<MemberLike>
{
    public void Configure(EntityTypeBuilder<MemberLike> builder)
    {
        builder.HasKey(like => new { like.SourceMemberId, like.TargetMemberId });

        builder.HasOne(like => like.SourceMember)
            .WithMany(member => member.LikedMembers)
            .HasForeignKey(like => like.SourceMemberId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(like => like.TargetMember)
            .WithMany(member => member.LikedByMembers)
            .HasForeignKey(like => like.TargetMemberId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
