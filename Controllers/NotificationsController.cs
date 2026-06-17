using CovoiturageApp.Data;
using CovoiturageApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CovoiturageApp.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationsController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Notifications
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var notifications = await _context.Notifications
                .Include(n => n.Offre)
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();

            // Mark all as read
            var unread = notifications.Where(n => !n.Lu).ToList();
            if (unread.Any())
            {
                foreach (var n in unread)
                {
                    n.Lu = true;
                }
                await _context.SaveChangesAsync();
            }

            return View(notifications);
        }
    }
}
