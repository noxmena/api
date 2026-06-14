using SchoolSystem.Models;
using SchoolSystem.Repos.GenericRepository;

namespace SchoolSystem.Repos.SttudentRepository
{
    public interface IStudent : IGenericRepo <Student>
    {
        
        Task<IEnumerable<Student>> GetStudents();
        Task <Student> GetStudentById(int id);
    }
}
