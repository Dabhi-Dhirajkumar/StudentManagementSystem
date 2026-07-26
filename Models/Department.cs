using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        public required string DepartmentName { get; set; }

        public List<Course>? Courses { get; set; }

        public List<Student>? Students { get; set; }
    }
}