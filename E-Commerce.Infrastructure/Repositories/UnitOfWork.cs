using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;

namespace E_Commerce.Infrastructure.Repositories
{
    public class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork

    {
        private readonly Dictionary<string, object> _repositories = [];
        public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            var TypeName = typeof(TEntity).Name; //Product
            if (_repositories.TryGetValue(TypeName, out object? value))
                return (IGenericRepository<TEntity, Tkey>)value;
            var Repo = new GenericRepository<TEntity, Tkey>(dbContext);
            _repositories[TypeName] = Repo;
            return Repo;
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        =>dbContext.SaveChangesAsync(ct);
        
    }
}
