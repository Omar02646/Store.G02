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


        
        Task<IEnumerable<TEntity>> GetAllAsync(bool TrackChanges = false);

        Task<TEntity?> GetByIdAsync(Tkey id);


        Task AddAsync(TEntity model);

        void Update(TEntity model);

        void Delete(TEntity model);
   
    }
}
