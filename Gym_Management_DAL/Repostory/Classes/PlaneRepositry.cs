using Gym_Management_DAL.Context;
using Gym_Management_DAL.Entities;
using Gym_Management_DAL.Repostory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_DAL.Repostory.Classes
{
    public class PlaneRepositry : IPlaneRepositary
    {
        private readonly GymDbContext _dbContext;
        public PlaneRepositry(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IEnumerable<Plane> GetAll() => _dbContext.Planes.ToList();

        public Plane? GetById(int id) => _dbContext.Planes.Find(id);

        public int Update(Plane plane)
        {
            _dbContext.Planes.Update(plane);
            return _dbContext.SaveChanges();
        }
    }
}
