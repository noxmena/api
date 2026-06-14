using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class Teacher
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        public List<Student> students { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }

    }
}
