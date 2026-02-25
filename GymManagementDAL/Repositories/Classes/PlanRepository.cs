using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
   
    
        public class PlanRepository : IPlanRepository
        {
            private readonly GymDbContext context;

            public PlanRepository(GymDbContext context)
            {
                this.context = context;
            }

            public int Add(Plan plan)
            {
                context.Plans.Add(plan);
                return context.SaveChanges();
            }

            public int Delete(int id)
            {
                var plan = GetById(id);
                if (plan is null)
                {
                    return 0;
                }
                context.Remove(plan);
                return context.SaveChanges();
            }

            public IEnumerable<Plan> GetAll() =>
            context.Plans.ToList();
            public Plan? GetById(int id) =>
               context.Plans.Find(id);

            public int Update(Plan plan)
            {
                context.Plans.Update(plan);
                return context.SaveChanges();
            }
        }
}
