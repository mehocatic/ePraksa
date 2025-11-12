using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Identity;

namespace ePraksa.Domain.Entities.Communication
{
    public class ChatMessage : BaseEntity
    {
        public int SenderId { get; set; }
        public User Sender { get; set; }

        public int ReceiverId { get; set; }
        public User Receiver { get; set; }

        public string Content { get; set; } = string.Empty;
        public DateTime SentDate { get; set; }
        public bool IsRead { get; set; }
    }
}
