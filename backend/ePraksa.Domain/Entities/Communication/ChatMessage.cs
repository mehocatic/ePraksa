using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Identity;

namespace ePraksa.Domain.Entities.Communication;

public class ChatMessage : BaseEntity
{
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;

    public User Sender { get; set; } = default!;
    public User Receiver { get; set; } = default!;
}
