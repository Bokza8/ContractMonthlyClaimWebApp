using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimWebApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace ContractMonthlyClaimWebApp.Controllers
{
    public class LecturerController : Controller
    {
        // Temporary in-memory list to store claims (for demo)
        private static List<Claim> claims = new List<Claim>();

        // GET: Lecturer/SubmitClaim
        [HttpGet]
        public IActionResult SubmitClaim()
        {
            return View();
        }

        // POST: Lecturer/SubmitClaim
        [HttpPost]
        public IActionResult SubmitClaim(Claim model)
        {
            if (ModelState.IsValid)
            {
                // Simulate saving to a database
                model.ClaimID = claims.Count + 1;
                model.Status = "Pending";
                claims.Add(model);

                ViewBag.Message = "Claim submitted successfully!";
                return RedirectToAction("ClaimSubmitted");
            }

            return View(model);
        }

        public IActionResult ClaimSubmitted()
        {
            return View();
        }

        // This method is just for testing so you can see all submitted claims
        public IActionResult ViewClaims()
        {
            return View(claims);
        }

        // Expose claims so the CoordinatorController can access them
        public static List<Claim> GetClaims()
        {
            return claims;
        }
    }
}
