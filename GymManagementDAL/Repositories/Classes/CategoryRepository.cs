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
    public class CategoryRepository : ICategoriesRepository
    {
        
            private readonly GymDbContext context;

            public CategoryRepository(GymDbContext context)
            {
                this.context = context;
            }

            public int Add(Category category)
            {
                context.Categories.Add(category);
                return context.SaveChanges();
            }

            public int Delete(int id)
            {
                var category = GetById(id);
                if (category is null)
                {
                    return 0;
                }
                context.Remove(category);
                return context.SaveChanges();
            }

            public IEnumerable<Category> GetAll() =>
            context.Categories.ToList();
            public Category? GetById(int id) =>
               context.Categories.Find(id);

            public int Update(Category category)
            {
                context.Categories.Update(category);
                return context.SaveChanges();
            }
    }
}

