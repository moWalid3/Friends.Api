using Friends.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Friends.Api.DataAccess.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.HasKey(message => message.Id);
        builder.Property(message => message.Content).HasMaxLength(2000).IsRequired();
        builder.Property(message => message.MessageSent).IsRequired();
        builder.HasIndex(message => new { message.SenderId, message.RecipientId, message.MessageSent });
        builder.HasIndex(message => new { message.RecipientId, message.SenderId, message.MessageSent });

        builder.HasOne(message => message.Sender)
            .WithMany()
            .HasForeignKey(message => message.SenderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(message => message.Recipient)
            .WithMany()
            .HasForeignKey(message => message.RecipientId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
