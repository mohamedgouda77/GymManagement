using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels;
using GymManagementDAL.Data.Configurations;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }



        public AnalyticsViewModel GetAnalyticsData()
        {

           var SessionRepository = _unitOfWork.GetRepository<Session>();

           return new AnalyticsViewModel
           {
               ActiveMembers = _unitOfWork.GetRepository<Membership>().GetAll(x => x.Status == "Active").Count(),
               TotalMembers = _unitOfWork.GetRepository<Member>().GetAll().Count(),
               Trainers = _unitOfWork.GetRepository<Trainer>().GetAll().Count(),
               UpcomingSessions = SessionRepository.GetAll(x => x.StartDate > DateTime.UtcNow).Count(),
               OngoingSessions = SessionRepository.GetAll(x => x.StartDate <= DateTime.UtcNow && x.EndDate >= DateTime.UtcNow).Count(),
               CompletedSessions = SessionRepository.GetAll(x => x.EndDate < DateTime.UtcNow).Count(),
           };
        }
    }
}
