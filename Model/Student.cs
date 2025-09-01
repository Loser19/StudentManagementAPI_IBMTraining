using System.ComponentModel.DataAnnotations;
namespace StudentManagementAPI.Model
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        public string Name { get; set; }
        public int Age { get; set; }
    }
}
