using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_Project.Models
{
    public class Student
    {
        [Key]
        [Required]

        public int StudentId { get; set; }
        [Required(ErrorMessage = "Student Name is required")]
        public string name { get; set; }
        [Required(ErrorMessage = "City is required")]
        public string city { get; set; }
    }
}