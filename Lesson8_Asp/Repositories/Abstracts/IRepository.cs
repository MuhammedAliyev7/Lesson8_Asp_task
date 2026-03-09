using Lesson8_Asp.Models.Entities.Abstracts;

namespace Lesson8_Asp.Repositories.Abstracts
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}