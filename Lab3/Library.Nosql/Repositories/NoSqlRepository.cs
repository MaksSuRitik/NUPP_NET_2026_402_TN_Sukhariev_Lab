using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;
using LiteDB;

namespace Library.Nosql.Repositories
{
    // Реалізація шаблону Репозиторій (IRepository<T>) для нереляційної БД LiteDB
    public class NoSqlRepository<T> : IRepository<T> where T : BaseModel
    {
        private readonly ILiteCollection<T> _collection;

        public NoSqlRepository(LibraryNoSqlContext context, string? collectionName = null)
        {
            _collection = context.GetCollection<T>(collectionName);
        }

        public Task<T> GetByIdAsync(int id)
        {
            var entity = _collection.FindById(id);
            return Task.FromResult(entity!);
        }

        public Task<IEnumerable<T>> GetAllAsync()
        {
            IEnumerable<T> items = _collection.FindAll().ToList();
            return Task.FromResult(items);
        }

        public Task AddAsync(T entity)
        {
            if (entity.ExternalId == Guid.Empty)
            {
                entity.ExternalId = Guid.NewGuid();
            }

            // LiteDB автоматично генерує int Id, якщо він дорівнює 0
            _collection.Insert(entity);
            return Task.CompletedTask;
        }

        public Task Update(T entity)
        {
            _collection.Update(entity);
            return Task.CompletedTask;
        }

        public Task Delete(T entity)
        {
            _collection.Delete(entity.Id);
            return Task.CompletedTask;
        }
    }
}
