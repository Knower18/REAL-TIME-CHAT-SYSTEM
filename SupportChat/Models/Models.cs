using Microsoft.AspNetCore.Identity;

namespace SupportChat.Models
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsOnline { get; set; } = false;
        public DateTime LastSeen { get; set; } = DateTime.UtcNow;
        public string FullName { get; set; } = string.Empty;
        public ICollection<Message> SentMessages { get; set; } = new List<Message>();
        public ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();
    }

    public class ChatSession
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
        public string? AdminId { get; set; }
        public ApplicationUser? Admin { get; set; }
        public string Status { get; set; } = "Open"; // Open, Closed
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ClosedAt { get; set; }
        public string Subject { get; set; } = string.Empty;
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }

    public class Message
    {
        public int Id { get; set; }
        public int ChatSessionId { get; set; }
        public ChatSession ChatSession { get; set; } = null!;
        public string SenderId { get; set; } = string.Empty;
        public ApplicationUser Sender { get; set; } = null!;
        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;
    }
}
