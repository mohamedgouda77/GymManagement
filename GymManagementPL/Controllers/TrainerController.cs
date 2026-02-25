using GymManagementBLL.Services.Classes;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;
        public TrainerController(ITrainerService trainerService) 
        { 
          _trainerService = trainerService;
        }

        public IActionResult Index()
        {
            var trainer = _trainerService.GetAllTrainers();
            return View(trainer);
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            var trainer = _trainerService.GetTrainerDetails(id);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]

        public IActionResult CreateTrainer(CreateTrainerViewModel input)
        {

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataMissed", "Check Missing Data");

                return View(nameof(Create), input);
            }

            bool result = _trainerService.CreateTrainer(input);

            if (result)
                TempData["SuccessMessage"] = "Trainer Created Successfully!";
            else
                TempData["ErrorMessage"] = "Trainer Failed To Create , Phone Number Or Email Already Exist!";

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
           var trainer = _trainerService.GetTrainerToUpdateView(id);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found ";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]

        public IActionResult Edit([FromRoute] int id , TrainerToUpdateViewModel input)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"{x.Key}: {string.Join(",", x.Value.Errors.Select(e => e.ErrorMessage))}");

                return Content(string.Join(" | ", errors));
            }


            bool result = _trainerService.UpdateTrainDetails(id, input);

            if (result)
                TempData["SuccessMessage"] = "Trainer Updated Successfully!";
            else
                TempData["ErrorMessage"] = "Trainer Failed To Update!";

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete([FromRoute] int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id Of Trainer Can Not Be Zero Or Negative!";
            }

            var trainer = _trainerService.GetTrainerDetails(id);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found! ";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.TrainerId = id;

            return View();

        }
        [HttpPost]
        public IActionResult DeleteConfirmed([FromForm] int id)
        {
            var result = _trainerService.RemoveTrainer(id);

            if (result)
                TempData["SuccessMessage"] = "Trainer Deleted Successfully!";
            else
                TempData["ErrorMessage"] = "Trainer Failed To Delete!";

            return RedirectToAction(nameof(Index));
        }
    }
}
