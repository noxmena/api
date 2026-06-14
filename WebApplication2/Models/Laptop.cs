namespace SchoolSystem.Models
{
    public class Laptop
    {
        public int Id { get; set; }
        public string Modele { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
    }
}
