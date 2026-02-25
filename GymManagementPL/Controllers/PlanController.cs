using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace GymManagementPL.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public IActionResult Index()
        {
            var plans = _planService.GetAllPlans();

            return View(plans);
        }
       
        public IActionResult Details(int id)
        {
            

            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Plan Id Can Not Be 0 Or Ngative ";
                return RedirectToAction(nameof(Index));
            }
            var plan = _planService.GetById(id);

            if (plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        public IActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id can Not Be 0 Or Negative ";
                return RedirectToAction(nameof(Index));
            }

            var plan = _planService.GetPlanToUpdate(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Updated ";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);

        }

        [HttpPost]
        public IActionResult Edit([FromRoute]int id , UpdatePlanViewModel input)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("WrongData", "Check Data Validation");
                return View(input);
            }

            var result = _planService.UpdatePlan(id, input);

            if (result)
                TempData["SuccessMessage"] = "Plan Updated Successfully!";
            else
                TempData["ErrorMessage"] = "Plan can Not Be Updated!";

            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        public IActionResult Activate(int id)
        {
            var result = _planService.Activate(id);

            if(result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed!";
            }

            else
            {
                TempData["ErrorMessage"] = "Failed To Change Plan Status";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
