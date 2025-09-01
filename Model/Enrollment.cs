using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Model
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime JoiningDate{ get; set; }
        // Navigation properties
        public virtual Student? Student { get; set; }
        public virtual Course? Course { get; set; }
    }
}
