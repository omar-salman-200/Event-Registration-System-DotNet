using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace EventRegistrationSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public List<Event> CreatedEvents { get; set; } = new List<Event>();
        public List<Registration> Registrations { get; set; } = new List<Registration>();
    }
}