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
    public class MemberShipRepository : IMemberShipRepository
    {

         private readonly GymDbContext context;

         public MemberShipRepository(GymDbContext context)
         {
                this.context = context;
         }

         public int Add(Membership membership)
         {
                context.Memberships.Add(membership);
                return context.SaveChanges();
         }

        public int Add(Member member)
        {
            throw new NotImplementedException();
        }

        public int Delete(int id)
            {
                var membership = GetById(id);
                if (membership is null)
                {
                    return 0;
                }
                context.Remove(membership);
                return context.SaveChanges();
            }

            public IEnumerable<Membership> GetAll() =>
            context.Memberships.ToList();
            public Membership? GetById(int id) =>
               context.Memberships.Find(id);

            public int Update(Membership membership)
            {
                context.Memberships.Update(membership);
                return context.SaveChanges();
            }

        public int Update(Member member)
        {
            throw new NotImplementedException();
        }

        IEnumerable<Member> IMemberShipRepository.GetAll()
        {
            throw new NotImplementedException();
        }

        Member? IMemberShipRepository.GetById(int id)
        {
            throw new NotImplementedException();
        }
    }   
}
