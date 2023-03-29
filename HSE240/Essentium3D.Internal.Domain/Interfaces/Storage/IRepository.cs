using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Internal.Domain.Interfaces.Storage
{
    public interface IRepository<T> where T : class, new ()
    {
        void Delete(Expression<Func<T, bool>> expression) ;
        void Delete(T item) ;
        void Update(Action updateSentence);
        void DeleteAll() ;
        T Single(Expression<Func<T, bool>> expression) ;
        System.Linq.IQueryable<T> All() ;
        void Add(T item) ;
        void Add(IEnumerable<T> items);
    }
}
