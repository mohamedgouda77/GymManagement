using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GymManagementDAL.Data.DataSeed
{
    public static class GymDataSeeding
    {
        public static bool SeedData(GymDbContext context)
        {
            try
            {
                if(!context.Categories.Any())
                {
                    var categories = LoadDataFromJsonFile<Category>("categories.json");

                    context.Categories.AddRange(categories);

                }

                if (!context.Plans.Any())
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json");
                    
                    context.Plans.AddRange(plans);
                }

                return context.SaveChanges() > 0;

            }
            catch 
            {
              return false; 
            }

        }




     
        private static List<T> LoadDataFromJsonFile<T>(string fileName)
        {
            var filebath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", fileName);


            if (!File.Exists(filebath))
                throw new FileNotFoundException();

            var jsonData = File.ReadAllText(filebath);

            var option = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            option.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(jsonData, option);

        }     
    }
}









