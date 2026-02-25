using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _context;
        public SessionRepository(GymDbContext context) : base(context) 
        {
            _context = context;
        }

        public IEnumerable<Session> GetAllSessionsWithTrainerAndCategory()
        {
            return _context.Sessions.
                 Include(x => x.Trainer)
                .Include(x => x.Category)
                .ToList();
        }

        public Session GetSessionWithTrainerandCategory(int sessinId)
        {
            return _context.Sessions
                .Include(x => x.Trainer)
                .Include(x => x.Category)
                .FirstOrDefault(x => x.Id == sessinId);
        }

        public int GetCountOfBookedSlots(int sessionId)
        {
            return _context.Bookings.Where(x => x.SessionId == sessionId).Count();
        }


    }
}
