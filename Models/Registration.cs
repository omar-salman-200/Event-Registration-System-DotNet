using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventRegistrationSystem.Models
{
    public class Registration
    {
        [Key]
        public int RegistrationId { get; set; }

        [ForeignKey("Event")]
        public int EventId { get; set; }
        public Event? Event { get; set; }  

        [ForeignKey("User")]
        public string UserId { get; set; } = "";
        public ApplicationUser? User { get; set; }  

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string Status { get; set; } = "Confirmed";
    }
}