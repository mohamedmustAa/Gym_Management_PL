using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_DAL.Entities
{
    public class Member : GymUser
    {
        //createdAt == joinDate
        public string ? Photo {  get; set; }

        public HealthRecord HealthRecord { get; set; }=null!;

        #region Member-MemberShip
        public ICollection<MemberShip> MemberShip { get; set; } = null!;
        #endregion
        #region Member-Sessionship
        public ICollection<MemberSession> MemberSession = null!;
        #endregion
    }
}
