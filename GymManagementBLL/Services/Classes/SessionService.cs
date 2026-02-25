using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.IdentityModel.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public SessionService(IUnitOfWork unitOfWork , IMapper mapper) 
        {
           _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var sessions = _unitOfWork.SessionRepository
                .GetAllSessionsWithTrainerAndCategory()
                .OrderByDescending(x => x.StartDate);

            if (sessions is null || !sessions.Any()) 
                return [];

            var MappedSession = _mapper.Map<IEnumerable<Session>,  IEnumerable<SessionViewModel>>(sessions);

            foreach (var session in MappedSession)
            {
                session.AvailableSlots = session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id);
            }

            return MappedSession;
            
        }
       
        public SessionViewModel? GetSessionById(int sessionId)
        {
            var session = _unitOfWork.SessionRepository.GetSessionWithTrainerandCategory(sessionId);

            if(session is null) return null;

            var MappedSession = _mapper.Map<Session, SessionViewModel>(session);

            MappedSession.AvailableSlots = session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(sessionId);

            return MappedSession;
        }
       
        public bool CreateSession(CreateSessionViewModel input)
        {
            if (!IsTrainerExists(input.TrainerId))
                return false;
            if(!IsCategoryExists(input.CategoryId))
                return false;
            if (!IsValidDate(input.StartDate,input.EndDate))
                return false;
              
            var session =  _mapper.Map<CreateSessionViewModel , Session>(input);

            _unitOfWork.GetRepository<Session>().Add(session);

            return _unitOfWork.SaveChanges() > 0;

        }

        public bool UpdateSession(int id, UpdateSessionViewModel input)
        {
           var session = _unitOfWork.GetRepository<Session>().GetById(id);

           if(!IsSessionAvailableForUpdate(session))
                return false;

           if(!IsTrainerExists(id))
                return false;

           if(!IsValidDate(session.StartDate , session.EndDate))
                return false;

            _mapper.Map(input, session);

            //session = _mapper.Map<UpdateSessionViewModel, Session>(input);
            
           session.UpdatedAt = DateTime.UtcNow;

           _unitOfWork.GetRepository<Session>().Update(session);

           return _unitOfWork.SaveChanges() > 0;

        }
       
        public UpdateSessionViewModel? GetSessioToUpdate(int sessionId)
        {
            var session = _unitOfWork.GetRepository<Session>().GetById(sessionId);
            if (session is null)
                return null;
   
            return _mapper.Map<Session , UpdateSessionViewModel>(session);
            
        }

        public bool RemoveSession(int sessionId)
        {
          var session  = _unitOfWork.GetRepository<Session>().GetById(sessionId);

            if (!IsSessionAvailableForRemove(session))
                return false;
            
            _unitOfWork.GetRepository<Session>().Delete(session);

            return _unitOfWork.SaveChanges() >= 0;
        
        }

        public IEnumerable<CategorySelectViewModel> GetCategoriesDropDown()
        {
            return _unitOfWork.GetRepository<Category>()
                .GetAll()
                .Select(c => new CategorySelectViewModel
                {
                    Id = c.Id,
                    Name = c.CategoryName
                }).ToList();
        }

        public IEnumerable<TrainerSelectViewModel> GetTrainersDropDown()
        {
            var trainers = _unitOfWork.GetRepository<Trainer>().GetAll();

            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }







        #region Helper Methods
        private bool IsTrainerExists(int trainerId)
        {
            var trainer = _unitOfWork.GetRepository<Category>().GetById(trainerId);
            return trainer is null ? false : true;
        }
        private bool IsCategoryExists(int categoryId) 
        { 
            var category = _unitOfWork.GetRepository<Category>().GetById(categoryId);
            return category is null ? false : true ;
        }
       
        private bool IsValidDate(DateTime startDate , DateTime endDate)
        {
            return endDate > startDate && startDate > DateTime.Now;
        }

        private bool IsSessionAvailableForUpdate(Session session)
        {
            if (session is null)
                return false;

            if(session.EndDate < DateTime.Now) 
                return false;

            if (session.StartDate < DateTime.Now)
                return false;

            var hasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;

            if (hasActiveBooking)
                return false;

            return true;
        }

        private bool IsSessionAvailableForRemove(Session session)
        {
            if (session is null)
                return false;

            if (session.StartDate > DateTime.Now)
                return false;

            if (session.StartDate < DateTime.Now && session.EndDate > DateTime.Now)
                return false;

            var hasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;

            if (hasActiveBooking)
                return false;

            return true;
        }
        #endregion

    }
}
