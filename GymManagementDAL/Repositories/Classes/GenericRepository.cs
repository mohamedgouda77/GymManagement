using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext _cotext;

        public GenericRepository(GymDbContext context)
        {
            _cotext = context;
        }

        public void Add(TEntity tentity) =>
            _cotext.Add(tentity);
            
        public void Delete(TEntity tentity) =>
            _cotext.Remove(tentity);
                  
        public IEnumerable<TEntity> GetAll(Func<TEntity, bool>? condition = null)
        {
           if(condition is not null)
             return _cotext.Set<TEntity>().AsNoTracking().Where(condition).ToList();
           else
             return _cotext.Set<TEntity>().AsNoTracking().ToList();
        }

        public TEntity? GetById(int id) =>
            _cotext.Set<TEntity>().Find(id);
       

        public void Update(TEntity tentity) =>       
            _cotext.Update(tentity);
           
        
    }
}
