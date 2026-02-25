using GymManagementBLL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    public interface ITrainerService
    {
        
        bool CreateTrainer(CreateTrainerViewModel model);
        bool UpdateTrainDetails(int trainerId,TrainerToUpdateViewModel model );
        bool RemoveTrainer(int trainerId);
        TrainerToUpdateViewModel? GetTrainerToUpdateView(int trainerId);
        IEnumerable<TrainerViewModel> GetAllTrainers();
        TrainerViewModel? GetTrainerDetails(int trainerId);

    }
}
