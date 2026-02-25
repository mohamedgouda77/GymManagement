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
    public class HealthRecordRepository :IHealthRecordRepository
    {
        private readonly GymDbContext context;

        public HealthRecordRepository(GymDbContext context)
        {
            this.context = context;
        }

        public int Add(HealthRecord healthRecord)
        {
            context.HealthRecords.Add(healthRecord);
            return context.SaveChanges();
        }

        public int Delete(int id)
        {
            var healthrecord = GetById(id);
            if (healthrecord is null)
            {
                return 0;
            }
            context.Remove(healthrecord);
            return context.SaveChanges();
        }

        public IEnumerable<HealthRecord> GetAll() =>
        context.HealthRecords.ToList();
        public HealthRecord? GetById(int id) =>
           context.HealthRecords.Find(id);

        public int Update(HealthRecord healthrecord)
        {
            context.HealthRecords.Update(healthrecord);
            return context.SaveChanges();
        }
    }
}
