using E_Greetings.Data;
using E_Greetings.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace E_Greetings.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult AddTemplate()
        {
            ViewBag.Categories = new SelectList(_context.Categories, "CategoryId", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddTemplate(CardTemplate model)
        {
            if (ModelState.IsValid)
            {
                _context.CardTemplates.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Template Added Successfully!";
                return RedirectToAction("AdminDashboard", "Dashboard");
            }
             ViewBag.Categories = new SelectList(_context.Categories, "CategoryId", "Name");
            return View(model);
        }
        
         public IActionResult AddCategory()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddCategory(Category model)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Category Added Successfully!";
                return RedirectToAction("AdminDashboard", "Dashboard");
            }
            return View(model);
        }
        public async Task<IActionResult> VerifyPayments()
        {
            var pendingSubscriptions = await _context.Subscriptions
                .Include(s => s.User)
                .Where(s => !s.IsActive)
                .OrderByDescending(s => s.StartDate)
                .ToListAsync();
            return View(pendingSubscriptions);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveSubscription(int subscriptionId)
        {
            var sub = await _context.Subscriptions.FindAsync(subscriptionId);
            if (sub != null)
            {
                sub.IsActive = true;
                // sub.EndDate can remain as is (1 month from start) or be extended from approval time
                // For simplicity, we keep it as is.
                await _context.SaveChangesAsync();
                TempData["Success"] = "Subscription Activated!";
            }
            return RedirectToAction("VerifyPayments");
        }
        public async Task<IActionResult> ManageTemplates()
        {
            var templates = await _context.CardTemplates.Include(t => t.Category).ToListAsync();
            return View(templates);
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        public async Task<IActionResult> Feedbacks()
        {
            var feedbacks = await _context.Feedbacks.OrderByDescending(f => f.SubmittedAt).ToListAsync();
            return View(feedbacks);
        }
        
        // Action to Delete Template (Functional requirement)
        [HttpPost]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
             var template = await _context.CardTemplates.FindAsync(id);
             if (template != null)
             {
                 _context.CardTemplates.Remove(template);
                 await _context.SaveChangesAsync();
                 TempData["Success"] = "Template deleted successfully.";
             }
             return RedirectToAction("ManageTemplates");
        }

        // Action to Toggle User Active Status (Functional requirement)
        [HttpPost]
        public async Task<IActionResult> ToggleUserStatus(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"User {(user.IsActive ? "activated" : "deactivated")} successfully.";
            }
            return RedirectToAction("Users");
        }
    }
}
