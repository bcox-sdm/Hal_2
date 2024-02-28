using Essentium3D.Internal.Domain.Interfaces.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Realms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Essentium3D.Storage.Repository
{
    public class GenericRepository<T> : IRepository<T> where T : class, new()

    {
        private readonly DbContext _dbContext;
        public GenericRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<T>  Add(T item)
        {
            _dbContext.Add<T>(item);
            await _dbContext.SaveChangesAsync();
            return item;
        }

        public async Task Add(IEnumerable<T> items)
        {
            await _dbContext.AddRangeAsync(items);
            await _dbContext.SaveChangesAsync();
        }

        public IQueryable<T> All()
        {
            return _dbContext.Set<T>();
        }


        public async Task Delete(Expression<Func<T, bool>> expression)
        {
            var toDelete = await _dbContext.Set<T>().Where(expression).ToListAsync();
            toDelete.ForEach(Delete => _dbContext.Remove<T>(Delete));
            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(T item)
        {
            _dbContext.Remove<T>(item);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAll()
        {
            var toDelete = await _dbContext.Set<T>().ToListAsync();
            toDelete.ForEach(Delete => _dbContext.Remove<T>(Delete));
            await _dbContext.SaveChangesAsync();
        }


        public async Task<T> Single(Expression<Func<T, bool>> expression)
        {
            return await _dbContext.Set<T>().Where(expression).FirstOrDefaultAsync();
        }

        public async Task Update(T item)
        {
            _dbContext.Update<T>(item);
            await _dbContext.SaveChangesAsync();

        }

        public async Task TruncateTable()
        {
            var table = GetTableName<T>();
            await _dbContext.Database.ExecuteSqlRawAsync($"DELETE FROM {table}");
        }

        private string GetTableName<T>() where T : class
        {
            

            var model = _dbContext.Model;
            var entityTypes = model.GetEntityTypes();
            var entityType = entityTypes.First(t => t.ClrType == typeof(T));
            var tableNameAnnotation = entityType.GetAnnotation("Relational:TableName");
            var tableName = tableNameAnnotation.Value.ToString();
            return tableName;
        }
    }
}
