using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimWebApp.Models;
using System.Linq;

namespace ContractMonthlyClaimWebApp.Controllers
{
    public class CoordinatorController : Controller
    {
        // GET: Coordinator/ApproveClaims
        public IActionResult ApproveClaims()
        {
            var claims = LecturerController.GetClaims();
            return View(claims);
        }

        // Approve a claim
        public IActionResult Approve(int id)
        {
            var claims = LecturerController.GetClaims();
            var claim = claims.FirstOrDefault(c => c.ClaimID == id);

            if (claim != null)
                claim.Status = "Approved";

            return RedirectToAction("ApproveClaims");
        }

        // Reject a claim
        public IActionResult Reject(int id)
        {
            var claims = LecturerController.GetClaims();
            var claim = claims.FirstOrDefault(c => c.ClaimID == id);

            if (claim != null)
                claim.Status = "Rejected";

            return RedirectToAction("ApproveClaims");
        }
    }
}
