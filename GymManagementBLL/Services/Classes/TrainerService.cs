using AutoMapper.Execution;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitofwork;

        public TrainerService(IUnitOfWork unitofwork)
        {
            _unitofwork = unitofwork ;
        }

        //Create Trainer
        public bool CreateTrainer(CreateTrainerViewModel model)
        {
            try
            {

                if (IsEmailExists(model.Email))
                {
                    return false;
                }
                if (IsPhoneExists(model.Phone))
                {
                    return false;
                }

                var trainer = new Trainer
                {
                    Name = model.Name,
                    Email = model.Email,
                    Phone = model.Phone,
                    DateOfBirth = model.DateOfBirth,                  
                    Address = new Address
                    {
                        BuildingNo = model.BuildingNumber,
                        City = model.City,
                        Street = model.Street,
                    },
                    Specialities =model.Specialties,

                };

                _unitofwork.GetRepository<Trainer>().Add(trainer);
                _unitofwork.SaveChanges();

                return true;
            }
            catch
            {
                return false;
            }

        }

        //Update
        public bool UpdateTrainDetails(int trainerId, TrainerToUpdateViewModel model)
        {
            var trainer = _unitofwork.GetRepository<Trainer>().GetById(trainerId) ;

            if (trainer is null)
                return false;
            var emailexist = _unitofwork.GetRepository<Trainer>()
                                            .GetAll(x => x.Email == model.Email && x.Id != trainerId);
            var phoneexist = _unitofwork.GetRepository<Trainer>()
                                        .GetAll(y => y.Phone == model.Phone && y.Id != trainerId);

            if (emailexist.Any() || phoneexist.Any())
            {
                return false;
            }

            trainer.Email = model.Email ;
            trainer.Phone = model.Phone;
            trainer.Address.BuildingNo =  model.BuildingNumber;
            trainer.Address.City = model.City;
            trainer.Address.Street = model.Street;
            trainer.Specialities = model.Specialties;
            trainer.UpdatedAt = DateTime.Now;

            _unitofwork.GetRepository<Trainer>().Update(trainer);
            _unitofwork.SaveChanges();

            return true;
        }

        //Aftar Update
        public TrainerToUpdateViewModel? GetTrainerToUpdateView(int trainerId)
        {
            var trainer = _unitofwork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer is null)
                return null;
            

            var trainerToUpdateViewModel = new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                Photo = trainer.Photo,
                Email = trainer.Email,
                Phone = trainer.Phone,
                BuildingNumber = trainer.Address.BuildingNo,
                City = trainer.Address.City,
                Street = trainer.Address.Street,

            };

           return trainerToUpdateViewModel;
        }

        //Remove
        public bool RemoveTrainer(int trainerId)
        {
            var Rep = _unitofwork.GetRepository<Trainer>();
            var trainerToRemove = Rep.GetById(trainerId);
            if (trainerToRemove is null || HasActiveSession(trainerId))
            {
                return false;
            }

            Rep.Delete(trainerToRemove);
            _unitofwork.SaveChanges();

            return true;
        }

        //Get All Trainers
        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var trainers = _unitofwork?.GetRepository<Trainer>().GetAll() ?? [];
            if (trainers is null || !trainers.Any())
            {
                return [];
            }

            var trainerviewmodel = trainers.Select(x => new TrainerViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Specialties = x.Specialities.ToString(),

            });

            return trainerviewmodel;
        }

        //Get Details
        public TrainerViewModel? GetTrainerDetails(int trainerId)
        {
            var trainer = _unitofwork?.GetRepository<Trainer>().GetById(trainerId);

            if (trainer is null)
            {
                return null;
            }

            var trainerviewmodel = new TrainerViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Photo = trainer.Photo,
                DateOfBirth = trainer.DateOfBirth.ToString(),
                Address = FormatAddress(trainer.Address)

            };

            return trainerviewmodel;

        }


        #region Helper Methods

        private string FormatAddress(Address address)
        {
            if (address == null)
                return "N/A";

            return $"{address.BuildingNo} , {address.City} , {address.Street} ";

        }

        private bool IsEmailExists(string email)
        {
            var existmember = _unitofwork?.GetRepository<Trainer>().GetAll(x => x.Email == email);
            return existmember is not null && existmember.Any();

        }

        private bool IsPhoneExists(string phone)
        {
            var existmember = _unitofwork?.GetRepository<Trainer>().GetAll(x => x.Phone == phone);
            return existmember is not null && existmember.Any();

        }

        private bool HasActiveSession(int id)
        {
            var activesession = _unitofwork.GetRepository<Session>().GetAll(x => x.TrainerId == id && x.StartDate > DateTime.Now ).Any();
            return activesession;

        }










        #endregion

    }
}
