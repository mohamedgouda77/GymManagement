using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PlanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public PlanViewModel? GetById(int id)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(id);

            if (plan is null)
            {
                return null;
            }

            return new PlanViewModel
            {
                //Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                IsActive = plan.IsActive,
            };

        }

        public UpdatePlanViewModel? GetPlanToUpdate(int planId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(planId); ;

            if (plan is null || plan.IsActive == false)
                return null;
            return new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,

            };
        }

        public bool UpdatePlan(int id, UpdatePlanViewModel input)
        {
            try
            {
                var plan = _unitOfWork.GetRepository<Plan>().GetById(id);

                if (plan is null || HasactiveMembership(id))
                    return false;

                plan.Description = input.Description;
                plan.Price = input.Price;
                plan.DurationDays = input.DurationDays;
                plan.Name = input.PlanName;

                _unitOfWork.GetRepository<Plan>().Update(plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception) { }
            
            return true;
        }

        public bool Activate(int planId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(planId);

            if (plan is null || HasactiveMembership(planId))
                return false;

            plan.IsActive = !plan.IsActive;

            plan.UpdatedAt = DateTime.Now;
            _unitOfWork.GetRepository<Plan>().Update(plan);
            return _unitOfWork.SaveChanges() > 0;

        }

        //Get All Plans
        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var plans = _unitOfWork.GetRepository<Plan>().GetAll() ?? [];

            if (plans == null || !plans.Any())
                return [];

            var planviewmodels = plans.Select(x => new PlanViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                DurationDays = x.DurationDays,
                Price = x.Price,
                IsActive = x.IsActive,
            });

            return planviewmodels;

        }


     #region Helper Methods
         private bool HasactiveMembership(int planId)
         {
            return _unitOfWork.GetRepository<Membership>()
                              .GetAll(x => x.PlanId == planId && x.Status == "Active")
                              .Any();
         }
     #endregion

    }
}

    

