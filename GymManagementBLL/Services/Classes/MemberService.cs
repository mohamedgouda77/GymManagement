using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Http.Headers;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberService(IUnitOfWork unitOfWork)                      
        {
            _unitOfWork = unitOfWork;
        }
        //Create Member
        public bool CreateMember(CreateMemberViewModel model)
        {
            try
            {
                if (IsEmailExists(model.Email))
                    return false;
                if(IsPhoneExists(model.Phone))
                    return false;

                var member = new Member
                {
                    Name = model.Name,
                    Email = model.Email,
                    Phone = model.Phone,
                    DateOfBirth = model.DateOfBirth,
                    Gender = model.Gender,
                    Address = new Address
                    {
                        BuildingNo = model.BuildingNumber,
                        City = model.City,
                        Street = model.Street,
                    },
                    HealthRecord = new HealthRecord
                    {
                        Height = model.HealthRecordViewModel.Height,
                        Weight = model.HealthRecordViewModel.Weight,
                        Note = model.HealthRecordViewModel.Note,
                    }
                };

                _unitOfWork.GetRepository<Member>().Add(member);
                _unitOfWork.SaveChanges();
                return true;
            }
            catch 
            { 
              return false;
            }
        }
       
        //Update
        public bool UpdateMemberDetails(int memberId, MemberToUpdateViewModel model)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null)
                return false;
            var emailexist = _unitOfWork.GetRepository<Member>()
                                            .GetAll(x => x.Email == model.Email && x.Id != memberId);
            var phoneexist = _unitOfWork.GetRepository<Member>()
                                        .GetAll(y => y.Phone == model.Phone && y.Id != memberId);

            if (emailexist.Any() ||  phoneexist.Any())
            {
                return false;
            }

            
            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.BuildingNo = model.BuildingNumber;
            member.Address.City = model.City;
            member.Address.Street = model.Street;
            member.UpdatedAt = DateTime.Now;

            _unitOfWork.GetRepository<Member>().Update(member);
            _unitOfWork.SaveChanges();

            return true;
        }

        //After Updating Data
        public MemberToUpdateViewModel? GetMemberToUpdate(int memberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null)
                return null;

            var memberToUpdateViewModel = new MemberToUpdateViewModel
            {

                Photo = member.Photo,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuildingNo,
                City = member.Address.City,
                Street = member.Address.Street,

            };

            return memberToUpdateViewModel;

        }

        //Remove
        public bool RemoveMember(int memberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null)
                return false;

            var activeBooking = _unitOfWork
                .GetRepository<Booking>()
                .GetAll(x => x.MemberId == memberId && x.Session!.StartDate > DateTime.Now);

            if (activeBooking.Any())
                return false;

            try
            {
                _unitOfWork.GetRepository<Member>().Delete(member);
                _unitOfWork.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }


        //GetMember
        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            
            var members = _unitOfWork.GetRepository<Member>().GetAll() ?? [] /* If Null ? Return Empty Collection*/;

            if (members is null || !members.Any())
            {
                return [];
            }

            var memberviewmodel = members.Select(x => new MemberViewModel
            {
              Id = x.Id,
              Photo = x.Photo,
              Name = x.Name,
              Email = x.Email,
              Phone = x.Phone,
              DateOfBirth =x.DateOfBirth.ToShortDateString(),
              Gender = x.Gender.ToString(),
              Address =FormatAddress(x.Address) ,
              //PlanName = x.MemberPlans?.FirstOrDefault()?.Plan?.Name,
              //MemberStartDate = x.MemberPlans?.FirstOrDefault()?.CreatedAt.ToShortDateString(),
              //MemberEndDate = x.MemberPlans?.FirstOrDefault()?.EndDate.ToShortDateString(),


            });

            return memberviewmodel;
        }

        //Get Member Details
        public MemberViewModel? GetMemberDetails(int memberId)
        {
            var member = _unitOfWork.GetRepository<Member>().GetById(memberId);
            if (member is null)
                return null ;

            var memberviewmodel = new MemberViewModel
            {
                Id = member.Id,
                Photo = member.Photo,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Gender = member.Gender.ToString(),
                Address = FormatAddress(member.Address),
            };

            var activeMembership = _unitOfWork.GetRepository<Membership>().GetAll(x => x.Id == memberId && x.Status == "Active")
                                                        .FirstOrDefault();
            if (activeMembership is not null)
            {
                var activePlan = _unitOfWork.GetRepository<Plan>().GetById(activeMembership.PlanId);

                memberviewmodel.PlanName = activePlan?.Name;
                memberviewmodel.MembershipStartDate = activePlan?.CreatedAt.ToShortDateString();
                memberviewmodel.MembershipEndDate = activeMembership?.EndDate.ToShortDateString();
            }
            return memberviewmodel;
        }

        //Get Member Health Record
        public HealthRecordViewModel? GetMemberHealthRecord(int memberId)
        {
            var memberHealthlRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(memberId);
            if (memberHealthlRecord is null) return null;
            var healthrecordViewModel = new HealthRecordViewModel
            {
                Height = memberHealthlRecord.Height,
                Weight = memberHealthlRecord.Weight,
                BloodType = memberHealthlRecord.BloodType,
                Note = memberHealthlRecord.Note,

            };

            return healthrecordViewModel;

        }

      



        #region Helper Methods
        private string FormatAddress(Address address)
        {
            if (address == null)
                return "N/A";

            return $"{address.BuildingNo} , {address.Street} , {address.City}";
        }

        private bool IsEmailExists(string email)
        {
            var existingmember = _unitOfWork.GetRepository<Member>().GetAll(x => x.Email == email);
            return existingmember is not null && existingmember.Any();
        }

        private bool IsPhoneExists(string phone)
        {
            var existingmember = _unitOfWork.GetRepository<Member>().GetAll(y => y.Phone == phone);
            return existingmember is not null && existingmember.Any();
        }

     

        #endregion

    }
}
