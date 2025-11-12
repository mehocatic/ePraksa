using ePraksa.Domain.Entities.Communication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ePraksa.Infrastructure.Database.Configurations.Communication
{
    public class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
    {
        public void Configure(EntityTypeBuilder<ChatMessage> builder)
        {
            builder.ToTable("ChatMessages");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Content)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(c => c.SentDate)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(c => c.Sender)
                 .WithMany(u => u.MessagesSent)
                  .HasForeignKey(c => c.SenderId)
    .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.Receiver)
                .WithMany(u => u.MessagesReceived)
                .HasForeignKey(c => c.ReceiverId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
