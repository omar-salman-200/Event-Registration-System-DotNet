using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventRegistrationSystem.Models
{
    public class Event
    {
        [Key]
        public int EventId { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        [Required]
        public DateTime Date { get; set; }

        [StringLength(200)]
        public string Location { get; set; } = "";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("User")]
        public string CreatedBy { get; set; } = "";

        public ApplicationUser? User { get; set; }  

        public int? Capacity { get; set; }

        public List<Registration> Registrations { get; set; } = new List<Registration>();
    }
}