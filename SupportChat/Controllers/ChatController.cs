using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportChat.Data;
using SupportChat.Models;

namespace SupportChat.Controllers
{
    [Authorize(Roles = "User")]
    public class ChatController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var sessions = await _db.ChatSessions
                .Where(s => s.UserId == user!.Id)
                .Include(s => s.Messages)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
            return View(sessions);
        }

        [HttpPost]
        public async Task<IActionResult> StartSession(string subject)
        {
            var user = await _userManager.GetUserAsync(User);
            var session = new ChatSession
            {
                UserId = user!.Id,
                Subject = subject,
                CreatedAt = DateTime.UtcNow
            };
            _db.ChatSessions.Add(session);
            await _db.SaveChangesAsync();
            return RedirectToAction("Session", new { id = session.Id });
        }

        public async Task<IActionResult> Session(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var session = await _db.ChatSessions
                .Include(s => s.Messages).ThenInclude(m => m.Sender)
                .Include(s => s.Admin)
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == user!.Id);

            if (session == null) return NotFound();

            // Mark messages as read
            var unread = session.Messages.Where(m => m.SenderId != user!.Id && !m.IsRead);
            foreach (var msg in unread) msg.IsRead = true;
            await _db.SaveChangesAsync();

            ViewBag.CurrentUserId = user!.Id;
            return View(session);
        }
    }
}
