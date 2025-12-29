using Gym_Management_BLL.ViewModels.MemberViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_BLL.Service.Interfaces
{
    internal interface IMemberService
    {
        IEnumerable<MemberViewModels> GetAllMember();
        MemberViewModels? GetMemberDetails(int MemberId);   
        bool CreateMember(CreateMemberViewModel createMember);
        UpdateViewModel? GetMemberForUpdate(int memberId);
        bool UpdateMember(int MemberId,UpdateViewModel updateMember);
        HealthRecordViewModel? GetMemberHealthRecord(int memberId);
        bool DeleteMember(int MemberId);
    }
}
