using SchoolSystem.Models;
using SchoolSystem.Repos.GenericRepository;

namespace SchoolSystem.Repos.TeacherRepository
{
    public interface ITeacher: IGenericRepo<Teacher> 

    {
        Task<Teacher> GetTeacherAsync(int id );
    }
}
