using Gym_Management_BLL.Service.Interfaces;
using Gym_Management_BLL.ViewModels.MemberViewModel;
using Gym_Management_DAL.Entities;
using Gym_Management_DAL.Repostory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gym_Management_BLL.Service.Classes
{
    internal class MemberService : IMemberService
    {
        private readonly IGenericRepositary<Member> _memberRepositary;
        private readonly IGenericRepositary<MemberShip> _memberShipRepositary;
        private readonly IPlaneRepositary _planeRepositary;
        private readonly IGenericRepositary<HealthRecord> _healthReccorRepository;

        public MemberService(IGenericRepositary<Member> memberRepoitary,
            IGenericRepositary<MemberShip> memberShipRepositary,
           IPlaneRepositary planeRepositary ,
           IGenericRepositary<HealthRecord> healthReccorRepository)
        {
            _memberRepositary = memberRepoitary;
            _memberShipRepositary = memberShipRepositary;
            _planeRepositary = planeRepositary;
            _healthReccorRepository = healthReccorRepository;
        }

        public bool CreateMember(CreateMemberViewModel createMember)
        {
            try
            {
                var emailexist = _memberRepositary.GetAll(x => x.Email == createMember.Email).Any();
                var phoneexist = _memberRepositary.GetAll(x => x.Phone == createMember.Phone).Any();
                if (emailexist || phoneexist) return false;
                var member = new Member()
                {
                    Name = createMember.Name,
                    Email = createMember.Email,
                    Phone = createMember.Phone,
                    Gender = createMember.Gender,
                    DateOfBirth = createMember.DateOfBirth,
                    Address = new Address()
                    {
                        City = createMember.City,
                        Street = createMember.Street,
                        BuildingNumber = createMember.BuildingNumber,
                    },
                    HealthRecord = new HealthRecord()
                    {
                        Height = createMember.HealthRecord.Height,
                        Width = createMember.HealthRecord.Weight,
                        BloodType = createMember.HealthRecord.BloodType,
                        Note = createMember.HealthRecord.Note,
                    }

                };
                return _memberRepositary.Add(member) > 0;
            }
            catch(Exception ex) 
            {
                return false;
            }

        }

        public IEnumerable<MemberViewModels> GetAllMember()
        {
            var Members = _memberRepositary.GetAll();
            if (Members is null || !Members.Any()) return [];
            var MemberViewModel = new List<MemberViewModels>();
            foreach (var member in Members) {
                var memberViewModel = new MemberViewModels()
                {
                    Id = member.Id,
                    Name = member.Name,
                    Phone = member.Phone,
                    photo = member.Photo,
                    Email = member.Email,
                    Gender=member.Gender.ToString(),
                };
                MemberViewModel.Add(memberViewModel);
            }
            return MemberViewModel;
        }

        public MemberViewModels? GetMemberDetails(int MemberId)
        {
            var member = _memberRepositary.GetById(MemberId);
            if (member == null) return null;
            var viewModel = new MemberViewModels()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString()
                Address=$"{member.Address.BuildingNumber},{member.Address.City} ,{member.Address.Street} ",
                photo=member.Photo,
            };
            var ActiveMemberShip = _memberShipRepositary.GetAll(x => x.MemberId == MemberId && x.Statues == "Active").FirstOrDefault();
            if(ActiveMemberShip is not null)
            {
                viewModel.MemberShipStartDate = ActiveMemberShip.CreateAt.ToShortDateString();
                viewModel.MemberShipEndDate = ActiveMemberShip.EndDate.ToShortDateString();
                var plane = _planeRepositary.GetById(ActiveMemberShip.PlaneId);
                viewModel.PlaneName = plane?.Name;

                    
            }
            return viewModel;
        }

        public HealthRecordViewModel? GetMemberHealthRecord(int memberId)
        {
            var memberHealthRecord = _healthReccorRepository.GetById(memberId);
            if (memberHealthRecord is null) return null;
            return new HealthRecordViewModel()
            {
                BloodType = memberHealthRecord.BloodType,
                Height = memberHealthRecord.Height,
                Weight = memberHealthRecord.Width,
                Note = memberHealthRecord.Note,
            };
        }
    }
}
