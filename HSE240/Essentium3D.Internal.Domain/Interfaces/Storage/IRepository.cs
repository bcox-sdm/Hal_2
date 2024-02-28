using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Storage
{
    public interface IRepository<T> where T : class, new ()
    {
        Task Delete(Expression<Func<T, bool>> expression) ;
        Task Delete(T item) ;
        Task Update(T item);
        Task DeleteAll() ;
        Task<T> Single(Expression<Func<T, bool>> expression) ;
        System.Linq.IQueryable<T> All() ;
        Task<T> Add(T item) ;
        Task Add(IEnumerable<T> items);
        Task TruncateTable();
    }
}
