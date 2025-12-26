using E_Greetings.Data;
using E_Greetings.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Greetings.Controllers
{
    [Authorize]
    public class SubscriptionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SubscriptionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(string emailList)
        {
            if (string.IsNullOrWhiteSpace(emailList))
            {
                TempData["Error"] = "Please provide email addresses.";
                return RedirectToAction("Subscribe", "Home");
            }

            var emails = emailList.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                  .Select(e => e.Trim())
                                  .Where(e => !string.IsNullOrEmpty(e))
                                  .ToList();

            if (emails.Count < 10)
            {
                TempData["Error"] = "You must provide at least 10 email addresses.";
                return RedirectToAction("Subscribe", "Home");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var subscription = new Subscription
            {
                UserId = Guid.Parse(userId),
                SubscriberEmails = string.Join(",", emails),
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(1), // Default 1 month
                IsActive = false, // Admin needs to approve
                PaymentReference = "PAY-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper() // Mock payment ref
            };

            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Subscription request submitted! Please wait for Admin approval.";
            return RedirectToAction("UserDashboard", "Dashboard");
        }
    }
}
