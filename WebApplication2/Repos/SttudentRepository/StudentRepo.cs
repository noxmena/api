using Microsoft.EntityFrameworkCore;
using SchoolSystem.AppDb;
using SchoolSystem.Models;
using SchoolSystem.Repos.GenericRepository;

namespace SchoolSystem.Repos.SttudentRepository
{
    public class StudentRepo : GenericRepo<Student>, IStudent
    {
        public StudentRepo(AppDbContext context) : base(context)
        {
        }

        public  async Task<Student> GetStudentById(int id)
        {
            return await _context.students.Include(x => x.laptop).Include(x => x.Teacher).FirstOrDefaultAsync(x => x.Id == id);

        }

        public async Task<IEnumerable<Student>> GetStudents()
        {
          return await _context.students.Include(x => x.laptop).Include(x => x.Teacher).ToListAsync();
        }
    }
}
