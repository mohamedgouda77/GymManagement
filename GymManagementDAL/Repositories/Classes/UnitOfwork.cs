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
    public class UnitOfwork : IUnitOfWork
    {
        private readonly GymDbContext _context;
        public ISessionRepository SessionRepository { get; set; } 

        private readonly Dictionary<string,object> repositories = new();
        public UnitOfwork(GymDbContext context , ISessionRepository sessionRepository )
        { 
          _context = context;
          SessionRepository= sessionRepository;
        }

        

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity
        {
            var entityname = typeof(TEntity).Name;

            if (repositories.TryGetValue(entityname, out object? value)) 
            {
                return (IGenericRepository<TEntity>) value;
            
            }

            var repository = new GenericRepository<TEntity>(_context);
            repositories.Add(entityname, repository);

            return repository;

        }

        public int SaveChanges() => 
          _context.SaveChanges();
        
    }
}
