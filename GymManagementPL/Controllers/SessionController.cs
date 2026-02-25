using GymManagementBLL.Services.Classes;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementPL.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        public SessionController(ISessionService sessionService) 
        {
          _sessionService = sessionService;
        }
        public IActionResult Index()
        {
            var sessions = _sessionService.GetAllSessions();

            if (sessions is null)
            {
                TempData["ErrorMessage"] = "Session Not Found!";
            }

            return View(sessions);
        }

        public IActionResult Create()
        {
            LoadCategoriesDropDown();
            LoadTrainersDropDown();
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateSessionViewModel input)
        {
            if (!ModelState.IsValid)
            {
                LoadCategoriesDropDown();
                LoadTrainersDropDown();
                return View(input);
            }

            var sessions = _sessionService.CreateSession(input);

            if (sessions)
            {
                TempData["SuccessMessage"] = "Session Created Successfully!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Create Session!";
                LoadCategoriesDropDown();
                LoadTrainersDropDown();
                return View(input);
            }

        }
       
        public IActionResult Details( int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Can Not Be 0 Or Negative";
                return RedirectToAction(nameof(Index));

            }

            var session = _sessionService.GetSessionById(id);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found!" ;
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Can Not Be 0 Or Negative";
               
                return RedirectToAction(nameof(Index));
            }

            
            var session = _sessionService.GetSessioToUpdate(id);
            

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Can Not Be Updated!";      
                return RedirectToAction(nameof(Index));
            }

            LoadTrainersDropDown() ;

            return View(session);
        }

        [HttpPost]
        public IActionResult Edit([FromRoute]int id , UpdateSessionViewModel input)
        {
            if (!ModelState.IsValid)
            {
                LoadTrainersDropDown();
                return View(input);
            }

            var result = _sessionService.UpdateSession(id , input);

            if (result)
                TempData["SuccessMessage"] = "Session Updated Successfully!";
            
            else
                TempData["ErrorMessage"] = "Failed To Update Session!";

            return RedirectToAction(nameof(Index));

        }

        public IActionResult Delete( [FromRoute] int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Of Session Can Not Be Zero Or Negative!";
            }

            var session = _sessionService.GetSessionById(id);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found! ";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.SessionId = id;

            return View();

        }

        [HttpPost]

        public IActionResult DeleteConfirmed([FromForm] int id)
        {
            var result = _sessionService.RemoveSession(id);

            if (result)
                TempData["SuccessMessage"] = "Session Deleted Successfully!";
            else
                TempData["ErrorMessage"] = "Session Can Not Be Deleted!";

            return RedirectToAction(nameof(Index));
        }









        #region Helper Methods

        public void LoadCategoriesDropDown()
        {
            var categories = _sessionService.GetCategoriesDropDown();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }
        public void LoadTrainersDropDown()
        {
            var trainers = _sessionService.GetTrainersDropDown();
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }

        #endregion
    }
}
