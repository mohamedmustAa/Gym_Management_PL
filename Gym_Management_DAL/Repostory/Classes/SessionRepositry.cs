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
    internal class SessionRepositry : GenericRepositary<Session>
    {
        private readonly GymDbContext _dbContext;
        public SessionRepositry(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
       
    }
}
