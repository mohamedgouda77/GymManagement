using GymManagementBLL.ViewModels;
using GymManagementBLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    public interface  ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();

        SessionViewModel? GetSessionById(int sessionId);
        bool CreateSession (CreateSessionViewModel input);
        bool UpdateSession (int sessionId ,UpdateSessionViewModel input);
        UpdateSessionViewModel? GetSessioToUpdate(int sessionId);
        bool RemoveSession (int sessionId);

        IEnumerable<CategorySelectViewModel> GetCategoriesDropDown();
        IEnumerable<TrainerSelectViewModel> GetTrainersDropDown();
    }
}
