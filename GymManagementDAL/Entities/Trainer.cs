using GymManagementDAL.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Entities
{
    public class Trainer :GymUser
    {
        public string? Photo { get; set; }
        public Specialties Specialities { get; set; }
        public ICollection<Session> Sessions { get; set; } = null!;
    }
}
