using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace dotnetapp.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        //Link with AspNetUser table for reference
        [JsonIgnore]
        public string? IdentityUserId {get;set;}

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        //[Required] (not need for this password)
        //Only keeping in case testcases fails for now.
        public string Password { get; set; }

        [Required]
        public string Username { get; set; }

        public string MobileNumber { get; set; }

        [Required]
        public string UserRole { get; set; }
        
        [JsonIgnore]
        public ICollection<Feedback>? Feedbacks { get; set; }
        [JsonIgnore]

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}