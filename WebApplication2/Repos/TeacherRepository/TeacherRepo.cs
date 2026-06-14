using Microsoft.EntityFrameworkCore;
using SchoolSystem.AppDb;
using SchoolSystem.Models;
using SchoolSystem.Repos.GenericRepository;

namespace SchoolSystem.Repos.TeacherRepository
{
    public class TeacherRepo : GenericRepo<Teacher>, ITeacher
    {
        public TeacherRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<Teacher> GetTeacherAsync(int id)
        {
          
            return await _context.teachers.Include(x => x.Subject).FirstOrDefaultAsync(x => x.Id == id);
        }
    
    }
}
