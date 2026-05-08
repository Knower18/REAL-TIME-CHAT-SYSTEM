using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportChat.Data;
using SupportChat.Models;

namespace SupportChat.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var sessions = await _db.ChatSessions
                .Include(s => s.User)
                .Include(s => s.Messages)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            ViewBag.TotalUsers = (await _userManager.GetUsersInRoleAsync("User")).Count;
            ViewBag.OpenSessions = sessions.Count(s => s.Status == "Open");
            ViewBag.TotalMessages = await _db.Messages.CountAsync();

            return View(sessions);
        }

        public async Task<IActionResult> Session(int id)
        {
            var admin = await _userManager.GetUserAsync(User);
            var session = await _db.ChatSessions
                .Include(s => s.Messages).ThenInclude(m => m.Sender)
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null) return NotFound();

            // Assign admin if none
            if (session.AdminId == null)
            {
                session.AdminId = admin!.Id;
                await _db.SaveChangesAsync();
            }

            // Mark as read
            var unread = session.Messages.Where(m => m.SenderId != admin!.Id && !m.IsRead);
            foreach (var msg in unread) msg.IsRead = true;
            await _db.SaveChangesAsync();

            ViewBag.CurrentUserId = admin!.Id;
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> CloseSession(int id)
        {
            var session = await _db.ChatSessions.FindAsync(id);
            if (session != null)
            {
                session.Status = "Closed";
                session.ClosedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> Users()
        {
            var users = await _userManager.GetUsersInRoleAsync("User");
            return View(users);
        }
    }
}
