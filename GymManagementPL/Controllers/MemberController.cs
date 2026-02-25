using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures.Buffers;
using Microsoft.IdentityModel.Tokens.Experimental;

namespace GymManagementPL.Controllers
{
    [Authorize(Roles = "SuperAdmin")] // Only The Super Admin Can Use This Page
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IActionResult Index()
        {
            var members = _memberService.GetAllMembers();
            return View(members);
        }

        public IActionResult MemberDetails(int id)
        {

            var member = _memberService.GetMemberDetails(id);

            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
                

            return View(member);
        }

        public IActionResult HealthRecordDetails(int id)
        {
          var member = _memberService.GetMemberHealthRecord(id);
            if(member == null)
             return RedirectToAction(nameof(Index));

          return View(member);

        }

        public IActionResult Create()
        {
          return View();
        }
        [HttpPost]

        public IActionResult CreateMember(CreateMemberViewModel input)
        {
            
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataMissed", "Check Missing Data");

                return View(nameof(Create),input);
            }

            bool result = _memberService.CreateMember(input);

            if (result)
                TempData["SuccessMessage"] = "Member Created Successfully!";
            else
                TempData["ErrorMessage"] = "Member Failed To Create , Phone Number Or Email Already Exist!";

            return RedirectToAction(nameof(Index));
        }

        public IActionResult MemberEdit(int id)
        {
            var member = _memberService.GetMemberToUpdate(id);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found! ";
                return RedirectToAction(nameof(Index));

            }
            return View(member);
        }

        [HttpPost]
        public IActionResult MemberEdit( [FromRoute] int id , MemberToUpdateViewModel input )
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"{x.Key}: {string.Join(",", x.Value.Errors.Select(e => e.ErrorMessage))}");

                return Content(string.Join(" | ", errors));
            }


            bool result = _memberService.UpdateMemberDetails(id,input);

            if (result)
                TempData["SuccessMessage"] = "Member Updated Successfully!";
            else
                TempData["ErrorMessage"] = "Member Failed To Update!";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete([FromRoute]int id)
        {
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Id Of Member Can Not Be Zero Or Negative!";
            }

            var member = _memberService.GetMemberDetails(id);

            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found! ";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MemberId = id;

            return View();

        }
        [HttpPost]
        public IActionResult DeleteConfirmed([FromForm] int id)
        {
            var result = _memberService.RemoveMember(id);

            if (result)
                TempData["SuccessMessage"] = "Member Deleted Successfully!";
            else
                TempData["ErrorMessage"] = "Member Failed To Delete!";

            return RedirectToAction(nameof(Index));
        }
    }
}
