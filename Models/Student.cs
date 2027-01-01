
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string Major { get; set; } = "";

        [Range(0, 20)]
        public double Grade { get; set; }
    }
}


