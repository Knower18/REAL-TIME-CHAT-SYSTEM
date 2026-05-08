using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SupportChat.Data;
using SupportChat.Models;

namespace SupportChat.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private static readonly Dictionary<string, string> _connections = new(); // userId -> connectionId

        public ChatHub(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public override async Task OnConnectedAsync()
        {
            var user = await _userManager.GetUserAsync(Context.User!);
            if (user != null)
            {
                _connections[user.Id] = Context.ConnectionId;
                user.IsOnline = true;
                user.LastSeen = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                // Notify all admins
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                foreach (var admin in admins)
                {
                    if (_connections.TryGetValue(admin.Id, out var adminConn))
                        await Clients.Client(adminConn).SendAsync("UserStatusChanged", user.Id, true);
                }
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = await _userManager.GetUserAsync(Context.User!);
            if (user != null)
            {
                _connections.Remove(user.Id);
                user.IsOnline = false;
                user.LastSeen = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                foreach (var admin in admins)
                {
                    if (_connections.TryGetValue(admin.Id, out var adminConn))
                        await Clients.Client(adminConn).SendAsync("UserStatusChanged", user.Id, false);
                }
            }
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(int sessionId, string content)
        {
            var sender = await _userManager.GetUserAsync(Context.User!);
            if (sender == null) return;

            var session = await _db.ChatSessions
                .Include(s => s.User)
                .Include(s => s.Admin)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null) return;

            var message = new Message
            {
                ChatSessionId = sessionId,
                SenderId = sender.Id,
                Content = content,
                SentAt = DateTime.UtcNow
            };

            _db.Messages.Add(message);
            await _db.SaveChangesAsync();

            var msgData = new
            {
                id = message.Id,
                senderName = sender.FullName,
                senderId = sender.Id,
                content = message.Content,
                sentAt = message.SentAt.ToString("hh:mm tt")
            };

            var connectionsToNotify = new HashSet<string>();

            connectionsToNotify.Add(Context.ConnectionId);

            
            if (_connections.TryGetValue(session.UserId, out var userConn))
                connectionsToNotify.Add(userConn);

            if (session.AdminId != null && _connections.TryGetValue(session.AdminId, out var adminConn))
                connectionsToNotify.Add(adminConn);

            foreach (var conn in connectionsToNotify)
                await Clients.Client(conn).SendAsync("ReceiveMessage", sessionId, msgData);

            // If no admin assigned yet, send notification to all admins
            if (session.AdminId == null)
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                foreach (var admin in admins)
                {
                    if (_connections.TryGetValue(admin.Id, out var ac))
                        await Clients.Client(ac).SendAsync("NewMessageNotification", sessionId, sender.FullName, content);
                }
            }
        }

        public async Task Typing(int sessionId, bool isTyping)
        {
            var user = await _userManager.GetUserAsync(Context.User!);
            if (user == null) return;

            var session = await _db.ChatSessions.FindAsync(sessionId);
            if (session == null) return;

            string? targetId = session.UserId == user.Id ? session.AdminId : session.UserId;
            if (targetId != null && _connections.TryGetValue(targetId, out var conn))
                await Clients.Client(conn).SendAsync("UserTyping", user.FullName, isTyping);
        }

        public async Task JoinSession(int sessionId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"session-{sessionId}");
        }

        public static bool IsUserOnline(string userId) => _connections.ContainsKey(userId);
    }
}