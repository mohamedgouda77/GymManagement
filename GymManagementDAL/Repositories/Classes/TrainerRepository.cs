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
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext context;

        public TrainerRepository(GymDbContext context)
        {
            this.context = context;
        }

        public int Add(Trainer trainer)
        {
            context.Add(trainer);
            return context.SaveChanges();
        }

        public int Delete(int id)
        {
            var trainer = GetById(id);
            if (trainer is null)
            {
                return 0;
            }
            return context.SaveChanges();
        }

        public IEnumerable<Trainer> GetAll() =>
            context.Trainers.ToList();
    
        public Trainer? GetById(int id) =>       
            context.Trainers.Find(id);
        
        public int Update(Trainer trainer)
        {
           context.Trainers.Update(trainer);
           return context.SaveChanges();
        }
    }
}
