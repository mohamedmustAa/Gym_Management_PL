using Gym_Management_DAL.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_DAL.Entities
{
   public class Trainer : GymUser
    {
        public Specialies Specialies { get; set; }
        public ICollection<Session> TrainerSessions { get; set; } = null!; 
        //HireDate == createAt
    }
}
