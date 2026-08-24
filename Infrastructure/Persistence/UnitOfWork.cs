using Domain.Contracts;
using Domain.Models;
using Persistence.Data;
using Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbContext;
        private readonly Dictionary<string, object> _repositories;

        public UnitOfWork(StoreDbContext dbContext)
        {
            this._dbContext = dbContext;
            _repositories= new Dictionary<string, object>();    
        }
        public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            var Type= typeof(TEntity).Name;
            if (!_repositories.ContainsKey(Type))
            {
             var repo=new GenericRepository<TEntity, Tkey>(_dbContext);
               
                _repositories.Add(Type, repo);  
            }
            return (IGenericRepository<TEntity, Tkey>) _repositories[Type]; 
        }

        public async Task<int> SaveChangesAync()
        {
            return await _dbContext.SaveChangesAsync(); 
        }
    }
}
