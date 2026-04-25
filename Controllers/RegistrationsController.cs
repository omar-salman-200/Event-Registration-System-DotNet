using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using EventRegistrationSystem.Data;
using EventRegistrationSystem.Models;
using EventRegistrationSystem.Services;

namespace EventRegistrationSystem.Controllers
{
    [Authorize]
    public class RegistrationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;

        public RegistrationsController(
            ApplicationDbContext context, 
            UserManager<ApplicationUser> userManager,
            IEmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
        }

       
        public async Task<IActionResult> MyRegistrations()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return NotFound();
            }

            var registrations = await _context.Registrations
                .Include(r => r.Event)
                .Where(r => r.UserId == currentUser.Id)
                .OrderByDescending(r => r.RegistrationDate)
                .ToListAsync();

            return View(registrations);
        }

        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EventRegistrations(int eventId)
        {
            var @event = await _context.Events
                .Include(e => e.Registrations)
                .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int eventId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return NotFound();
            }

            var @event = await _context.Events.FindAsync(eventId);
            if (@event == null)
            {
                return NotFound();
            }

          
            var existingRegistration = await _context.Registrations
                .FirstOrDefaultAsync(r => r.EventId == eventId && r.UserId == currentUser.Id);

            if (existingRegistration != null)
            {
                TempData["ErrorMessage"] = "You are already registered for this event.";
                return RedirectToAction("Details", "Events", new { id = eventId });
            }

            
            if (@event.Capacity.HasValue)
            {
                var currentRegistrations = await _context.Registrations
                    .CountAsync(r => r.EventId == eventId);
                
                if (currentRegistrations >= @event.Capacity.Value)
                {
                    TempData["ErrorMessage"] = "This event is at full capacity.";
                    return RedirectToAction("Details", "Events", new { id = eventId });
                }
            }

            var registration = new Registration
            {
                EventId = eventId,
                UserId = currentUser.Id,
                RegistrationDate = DateTime.Now,
                Status = "Confirmed"
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

          
            try
            {
                if (!string.IsNullOrEmpty(currentUser.Email))
                {
                    await _emailService.SendRegistrationConfirmationAsync(
                        currentUser.Email, 
                        @event.Title, 
                        $"{currentUser.FirstName} {currentUser.LastName}");
                }
            }
            catch
            {
                
            }

            TempData["SuccessMessage"] = "Successfully registered for the event! Check your email for confirmation.";
            return RedirectToAction("Details", "Events", new { id = eventId });
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelRegistration(int registrationId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return NotFound();
            }

            var registration = await _context.Registrations
                .Include(r => r.Event)
                .FirstOrDefaultAsync(r => r.RegistrationId == registrationId && r.UserId == currentUser.Id);

            if (registration == null)
            {
                return NotFound();
            }

            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Registration cancelled successfully.";
            return RedirectToAction("MyRegistrations");
        }

        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRegistration(int registrationId)
        {
            var registration = await _context.Registrations
                .Include(r => r.Event)
                .FirstOrDefaultAsync(r => r.RegistrationId == registrationId);

            if (registration == null)
            {
                return NotFound();
            }

            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Registration deleted successfully.";
            return RedirectToAction("EventRegistrations", new { eventId = registration.EventId });
        }
    }
}
