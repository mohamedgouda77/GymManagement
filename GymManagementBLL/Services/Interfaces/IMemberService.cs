using GymManagementBLL.ViewModels;
using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    public interface IMemberService
    {
        bool CreateMember(CreateMemberViewModel model);
        bool UpdateMemberDetails(int memberId, MemberToUpdateViewModel model );
        MemberToUpdateViewModel? GetMemberToUpdate(int memberId);
        bool RemoveMember(int memberId);
        IEnumerable<MemberViewModel> GetAllMembers();
        MemberViewModel? GetMemberDetails(int memberId);
        HealthRecordViewModel? GetMemberHealthRecord(int memberId);


    }
}
