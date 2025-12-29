using Gym_Management_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_DAL.Repostory.Interfaces
{
    internal interface IUnitOfWork
    {
        IGenericRepositary<TEntity>GetRepository<TEntity>() where TEntity : BaseEntity ,new();
        int SaveChanges();
    }
}
