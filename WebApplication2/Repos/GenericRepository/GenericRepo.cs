using Microsoft.EntityFrameworkCore;
using SchoolSystem.AppDb;

namespace SchoolSystem.Repos.GenericRepository
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {

        protected readonly AppDbContext _context;
        private DbSet<T> _dbSet;

        public GenericRepo(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task Add(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public async Task Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetbyId(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task SaveChange()
        {
            await _context.SaveChangesAsync();
        }

        public async Task Update(T entity)
        {
            _dbSet.Update(entity);
        }
    }
}
