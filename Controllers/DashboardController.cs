using E_Greetings.Data;
using E_Greetings.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace E_Greetings.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("AdminDashboard");
            }
            return RedirectToAction("UserDashboard");
        }

        public async Task<IActionResult> UserDashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return RedirectToAction("Login", "Auth");

            var sentCards = await _context.SentCards
                .Include(c => c.Template)
                .Where(c => c.UserId.ToString() == userId)
                .OrderByDescending(c => c.SentAt)
                .ToListAsync();

            var subscription = await _context.Subscriptions
                .Where(s => s.UserId.ToString() == userId && s.IsActive && s.EndDate > DateTime.UtcNow)
                .FirstOrDefaultAsync();

            ViewBag.Subscription = subscription;
            return View(sentCards);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            var totalUsers = await _context.Users.CountAsync();
            var totalSentCards = await _context.SentCards.CountAsync();
            var premiumUsers = await _context.Subscriptions.CountAsync(s => s.IsActive);
            
            // Dummy revenue calculation or from generic transaction log if we had one
            var revenue = premiumUsers * 9.99; 

            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalSentCards = totalSentCards;
            ViewBag.PremiumUsers = premiumUsers;
            ViewBag.Revenue = revenue;

            var recentTransactions = await _context.SentCards
                .Include(s => s.User)
                .OrderByDescending(s => s.SentAt)
                .Take(10)
                .ToListAsync();

            return View(recentTransactions);
        }
    }
}
