using Furni.Web.Models.BaseEntities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Furni.Web.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        DbSet<T> Table { get; }
        Task<bool> AddAsync(T entity);
        bool Remove(T entity );
        bool Update(T entity);
        IQueryable<T> GetAll(bool isTracking,params string[] includes);
        IQueryable<T> GetAllWhere(Expression<Func<T, bool>> predicate,bool isTracking,params string[] includes);
        Task<T> GetByIdAsync(int id,bool isTracking,params string[] includes);
       Task<T> GetWhereAsync(Expression<Func<T,bool>> predicate,bool isTracking,params string[] includes);
        Task<int> SaveAsync();



    }
}
