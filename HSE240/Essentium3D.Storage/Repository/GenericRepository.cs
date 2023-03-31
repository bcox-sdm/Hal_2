using Essentium3D.Internal.Domain.Interfaces.Storage;
using Realms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Repository
{
    public class GenericRepository<T> : IRepository<T> where T : class, IRealmObject, new()

    {
        private readonly Realm _dbContext;
        public GenericRepository(Realm dbContext)
        {
            _dbContext = dbContext;
        }
        public void  Add(T item)
        {
            _dbContext.Write(() =>
            {
                _dbContext.Add<T>(item);
            });
        }

        public void Add(IEnumerable<T> items)
        {
            _dbContext.Write(() =>
            {
                _dbContext.Add<T>(items);
            });
        }

        public IQueryable<T> All()
        {
            return _dbContext.All<T>();
        }


        public void Delete(Expression<Func<T, bool>> expression)
        {
            var toDelete = _dbContext.All<T>().Where(expression).ToList();
            _dbContext.Write(() =>
            {
                toDelete.ForEach(Delete => _dbContext.Remove(Delete));
            });
        }

        public void Delete(T item)
        {
            _dbContext.Write(() =>
            {
                _dbContext.Remove(item);
            });
        }

        public void DeleteAll()
        {
            _dbContext.Write(() =>
            {
                _dbContext.RemoveAll<T>();
            });
        }


        public T Single(Expression<Func<T, bool>> expression)
        {
            return _dbContext.All<T>().Where(expression).FirstOrDefault();
        }

        public void Update( Action updateSentence)
        {
            _dbContext.Write(() =>
            {
                 updateSentence();
            });
        }
    }
}
