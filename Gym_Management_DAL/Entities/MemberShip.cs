using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_DAL.Entities
{
    public class MemberShip : BaseEntity
    {
        public DateTime EndDate { get; set; }
        public string Statues {
            get {
                if (EndDate > DateTime.Now)
                    return "expired";
                else
                {
                    return "active";
                }
            }
        }
        public Member Member { get; set; } = null!;
        public int MemberId {  get; set; }
        public Plane Plane { get; set; } = null!;
        public int PlaneId {  get; set; }
    }
}
