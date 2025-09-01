using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Model
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        [Required]
        public string Title { get; set; }
        public int Credits { get; set; }
    }
}
