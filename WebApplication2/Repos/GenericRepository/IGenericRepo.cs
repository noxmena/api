namespace SchoolSystem.Repos.GenericRepository
{
    public interface IGenericRepo <T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
        Task <T> GetbyId(int id);
        Task Add(T entity);
        Task Update (T entity);
        Task Delete (T entity);
        Task SaveChange();
    }
}
