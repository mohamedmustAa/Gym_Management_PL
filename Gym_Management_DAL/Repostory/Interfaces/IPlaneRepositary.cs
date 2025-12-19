using Gym_Management_DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_DAL.Repostory.Interfaces
{
    public interface IPlaneRepositary
    {
        IEnumerable<Plane> GetAll();
        Plane? GetById(int id);
        int Update(Plane plane);
    }
}
