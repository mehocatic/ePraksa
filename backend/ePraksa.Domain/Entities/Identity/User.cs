using ePraksa.Domain.Common;
using ePraksa.Domain.Entities.Communication;

namespace ePraksa.Domain.Entities.Identity;

public class User : BaseEntity
{
    public string Email { get; set; } = default!;
    //public string Password { get; set; } = default!;
    public string UserType { get; set; } = default!; // student / company / admin
    public bool IsActive { get; set; } = true;
    public bool IsEnabled { get; set; } = true;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    public ICollection<ChatMessage> MessagesSent { get; set; } = new List<ChatMessage>();
    public ICollection<ChatMessage> MessagesReceived { get; set; } = new List<ChatMessage>();
}
