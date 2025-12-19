using Gym_Management_DAL.Context;
using Gym_Management_DAL.Entities;
using Gym_Management_DAL.Repostory.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_DAL.Repostory.Classes
{
    public class GenericRepositary<TEntity> : IGenericRepositary<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymDbContext _dbContext;
        public GenericRepositary(GymDbContext dbContext)
        {
            _dbContext = dbContext;  
        }
        public int Add(TEntity entity)
        {
           _dbContext.Set<TEntity>().Add(entity);
            return _dbContext.SaveChanges();
        }

        public int Delete(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
            return _dbContext.SaveChanges();
        }

        public IEnumerable<TEntity> GetAll() => _dbContext.Set<TEntity>().ToList();

        public IEnumerable<TEntity> GetAll(Func<TEntity, bool>? condition = null)
        {
            if(condition is null)
            {
                return _dbContext.Set<TEntity>().AsNoTracking().ToList();

            }
            else
            {
                return _dbContext.Set<TEntity>().AsNoTracking().Where(condition).ToList();
            }
                
             }

        public TEntity? GetById(int id) => _dbContext.Set<TEntity>().Find(id);

        public int Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);
            return _dbContext.SaveChanges();
        }
    }
}
