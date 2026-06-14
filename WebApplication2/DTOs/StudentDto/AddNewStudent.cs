using SchoolSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.DTOs.StudentDto
{
    public class AddNewStudent
    {
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }

        public List<int> ?Teachers { get; set; }
        public string? laptopmodel { get; set; }
    }
 

}
