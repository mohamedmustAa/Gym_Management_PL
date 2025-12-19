using Gym_Management_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_DAL.Repostory.Interfaces
{
    public interface IGenericRepositary<IEntity> where IEntity : BaseEntity ,new()
    {
        IEnumerable<IEntity> GetAll(Func<IEntity ,bool>? condition=null);
        IEntity GetById(int id);
        int Add(IEntity session);
        int Update(IEntity session);
        int Delete(IEntity session);
    }
}
