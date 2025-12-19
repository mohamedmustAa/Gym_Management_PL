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
    internal class MemberReppository : GenericRepositary<Member>
    {
        private readonly GymDbContext _dbContext;
        public MemberReppository(GymDbContext dbContext) : base (dbContext) 
        {
            this._dbContext = dbContext;
        }
        
    }
}
