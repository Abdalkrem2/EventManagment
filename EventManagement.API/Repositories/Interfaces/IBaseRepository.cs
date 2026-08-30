namespace EventManagement.API.Repositories.Interfaces
{
    public interface IBaseRepository<TEntity,TKey> where TEntity : class//هاد بيحط شرط على الأنواع المسموحة
    {
        Task<TEntity?> GetByIdAsync(TKey id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity> AddAsync(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<bool> SaveChangesAsync();

    }
}
