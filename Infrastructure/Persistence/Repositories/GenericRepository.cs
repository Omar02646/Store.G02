using Domain.Contracts;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class GenericRepository<TEntity, Tkey> : IGenericRepository<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
    {
        private readonly StoreDbContext _dbContext;

        public GenericRepository(StoreDbContext dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool TrackChanges = false)
        {
            if (typeof(TEntity) == typeof(Product))
            {
                return TrackChanges ?
                    await _dbContext.Products
                        .Include(P => P.ProductBrand)
                        .Include(P => P.ProductType)
                        .ToListAsync() as IEnumerable<TEntity>
                    :
                    await _dbContext.Products
                        .Include(P => P.ProductBrand)
                        .Include(P => P.ProductType)
                        .AsNoTracking()
                        .ToListAsync() as IEnumerable<TEntity>;
            }

            return TrackChanges ?
                await _dbContext.Set<TEntity>().ToListAsync()
                :
                await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(Tkey id)
        {
            if (typeof(TEntity) == typeof(Product))
            {
                return await _dbContext.Products
                       .Include(P => P.ProductBrand)
                       .Include(P => P.ProductType).FirstOrDefaultAsync(P=>P.Id==id as int?) as TEntity;
                       


            }



                return await _dbContext.Set<TEntity>().FindAsync(id);
        }

        public async Task AddAsync(TEntity model)
        {
            await _dbContext.Set<TEntity>().AddAsync(model);
        }
        public void Update(TEntity model)
        {
            _dbContext.Update(model);    
        }
        public void Delete(TEntity model)
        {
            _dbContext.Remove(model);
          
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, Tkey> spec, bool TrackChanges = false)
        {
           return await ApplySpecification(spec).ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, Tkey> spec)
        {
            return await ApplySpecification(spec).FirstOrDefaultAsync();

        }



        private IQueryable<TEntity> ApplySpecification(ISpecification<TEntity, Tkey> spec)
        {

            return  SpecificationEvaluator.GetQuery<TEntity, Tkey>(_dbContext.Set<TEntity>(), spec);
                
                
         }

        public async Task<int> CountAsync(ISpecification<TEntity, Tkey> spec)
        {
            
            return await ApplySpecification(spec).CountAsync();
        }


    }







}

