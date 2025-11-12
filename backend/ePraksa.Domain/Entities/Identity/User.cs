using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Communication;

namespace ePraksa.Domain.Entities.Identity;

public class User : BaseEntity
{
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = string.Empty;
    public string UserType { get; set; } = default!;  // student / company / admin
    public bool IsEnabled { get; set; } = true;       
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    // navigation properties (Chat)
    public ICollection<ChatMessage> MessagesSent { get; set; } = new List<ChatMessage>();
    public ICollection<ChatMessage> MessagesReceived { get; set; } = new List<ChatMessage>();
}
