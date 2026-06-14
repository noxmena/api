using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.DTOs.TeacherDTO
{
    public class GetTeacherDto
    {
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        public int SubjectId { get; set; }
    }
}
