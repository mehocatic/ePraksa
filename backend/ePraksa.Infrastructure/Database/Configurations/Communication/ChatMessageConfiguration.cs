using ePraksa.Domain.Entities.Communication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Communication;

public class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> b)
    {
        b.ToTable("chat_message");

        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("message_id");

        b.Property(x => x.SenderId).HasColumnName("sender_id");
        b.Property(x => x.ReceiverId).HasColumnName("receiver_id");
        b.Property(x => x.Content).HasColumnName("content").IsRequired();
        b.Property(x => x.SentAt).HasColumnName("sent_at").HasDefaultValueSql("GETDATE()");
        b.Property(x => x.IsRead).HasColumnName("is_read").HasDefaultValue(false);

        b.HasOne(x => x.Sender)
            .WithMany(u => u.MessagesSent)
            .HasForeignKey(x => x.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasOne(x => x.Receiver)
            .WithMany(u => u.MessagesReceived)
            .HasForeignKey(x => x.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
