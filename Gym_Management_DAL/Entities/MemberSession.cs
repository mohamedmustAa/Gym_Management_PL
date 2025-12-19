using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_DAL.Entities
{
    public  class MemberSession :BaseEntity
    {
        public Session Session { get; set; } = null!;
        public int SessionId {  get; set; }
        public Member Member { get; set; } = null!;
        public int MemberId { get; set; }
        public bool IsAttended {  get; set; }
    }
}
