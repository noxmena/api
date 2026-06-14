using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required]

        public string Name { get; set; }
        [Required]
        public string Email { get; set; } 
        
        public List<Teacher> Teacher { get; set; }
        public Laptop laptop { get; set; }
    }
}
