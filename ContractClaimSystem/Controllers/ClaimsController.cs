using Microsoft.AspNetCore.Mvc;
using ContractClaimSystem.Data; 
using ContractClaimSystem.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Http;


namespace ContractClaimSystem.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ClaimsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }


        [HttpGet]
        public IActionResult Submit()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(Claim claim, IFormFile SupportingDocumentFile)
        {
            if (ModelState.IsValid)
            {
                // Handle file upload
                if (SupportingDocumentFile != null && SupportingDocumentFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(SupportingDocumentFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await SupportingDocumentFile.CopyToAsync(fileStream);
                    }

                    claim.SupportingDocumentName = SupportingDocumentFile.FileName;
                    claim.SupportingDocumentPath = "/uploads/" + uniqueFileName;
                }

                claim.SubmissionDate = DateTime.Now;
                claim.Status = ClaimStatus.Submitted;

                _context.Claims.Add(claim);
                await _context.SaveChangesAsync();

                return RedirectToAction("Track");
            }
            return View(claim);
        }


        [HttpGet]
        public async Task<IActionResult> Track()
        {
            var claims = await _context.Claims.ToListAsync();
            return View(claims);
        }





        public IActionResult Index()
        {
            return View();
        }
    }
}
