using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public interface IGenericRepository<TEntity,Tkey>where TEntity : BaseEntity<Tkey>
    {



        Task<int> CountAsync(ISpecification<TEntity,Tkey> spec);
        
        Task<IEnumerable<TEntity>> GetAllAsync(bool TrackChanges = false);
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity,Tkey> spec,bool TrackChanges = false);

        Task<TEntity?> GetByIdAsync(Tkey id);
        Task<TEntity?> GetByIdAsync(ISpecification<TEntity, Tkey> spec);


        Task AddAsync(TEntity model);

        void Update(TEntity model);

        void Delete(TEntity model);
   
    }
}
