using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    public class BookingRepository
    {
        private readonly GymDbContext context;

        public BookingRepository(GymDbContext context)
        {
            this.context = context;
        }

        public int Add(Booking booking)
        {
            context.Bookings.Add(booking);
            return context.SaveChanges();
        }

        public int Delete(int id)
        {
            var booking = GetById(id);
            if (booking is null)
            {
                return 0;
            }
            context.Remove(booking);
            return context.SaveChanges();
        }

        public IEnumerable<Booking> GetAll() =>
        context.Bookings.ToList();
        public Booking? GetById(int id) =>
           context.Bookings.Find(id);

        public int Update(Booking booking)
        {
            context.Bookings.Update(booking);
            return context.SaveChanges();
        }
    }
}
