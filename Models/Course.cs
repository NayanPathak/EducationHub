using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace dotnetapp.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        public DateTime CourseStartDate { get; set; }

        public DateTime CourseEndDate { get; set; }

        public string Category { get; set; }

        public string Level { get; set; }
        //Take a look for (JsonIgnore) here too or else 
        // add Json Ignore code in program.cs file.
        [JsonIgnore]
        public ICollection<Enrollment>? Enrollments { get; set; }
        [JsonIgnore]

        public ICollection<Material>? Materials { get; set; }
    }
}