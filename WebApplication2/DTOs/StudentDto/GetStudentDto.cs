using SchoolSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.DTOs.StudentDto
{
    public class GetStudentDto
    {

        public string Name { get; set; }
        [Required]
        public string Email { get; set; }

        public List<GetTeacherForStudent> Teacher { get; set; }
        public Getlaptop laptop { get; set; }
    }
    public class Getlaptop
    {
        public string Modele { get; set; }
    }
    public class GetTeacherForStudent
    {
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string PhoneNumber { get; set; }

    }
}
