using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusMarketingSystem.Data;
using NexusMarketingSystem.Models;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace NexusMarketingSystem.Controllers
{

	
	public class ServicesController : Controller
    {
		private readonly NexusDbContext _context;
		private readonly IWebHostEnvironment _webHostEnvironment;

		public ServicesController(NexusDbContext context, IWebHostEnvironment webHostEnvironment)
		{
			_context = context;
			_webHostEnvironment = webHostEnvironment;
		}

		public IActionResult Index()
        {
            return View();
        }

		public IActionResult GetPlansByCategory(string category)
		{
			var filteredPlans = _context.InternetPlans
				.Where(p => p.Category.ToLower() == category.ToLower())
				.ToList();

			return PartialView("InternetPlans", filteredPlans);
		}

		public IActionResult Dialup()
		{
			var dialupPlans = _context.InternetPlans
				.Where(p => p.Category.ToLower() == "dialup")
				.ToList();

			return View("Dialup", dialupPlans);
		}

		public IActionResult Broadband()
		{
			var broadbandPlans = _context.InternetPlans
				.Where(p => p.Category.ToLower() == "broadband")
				.ToList();

			return View("Broadband", broadbandPlans);
		}

		public IActionResult Landline()
		{
			var landlinePlans = _context.InternetPlans
				.Where(p => p.Category.ToLower() == "landline")
				.ToList();

			return View("Landline", landlinePlans);
		}


		public async Task<IActionResult> CoverageArea()
		{
			var areas = await _context.ServiceAreas
							.Include(sa => sa.Services)    
							.ToListAsync();

			return View(areas);  
		}


		public IActionResult NetworkMap()
		{
			return View();
		}
		[HttpGet]
		public async Task<IActionResult> GetServiceAreas()
		{
			var areas = await _context.ServiceAreas
				.Include(sa => sa.Services)
				.Select(sa => new
				{
					city = sa.City,
					lat = sa.Lat,
					lng = sa.Lng,
					services = sa.Services.Select(s => s.Name).ToList()
				})
				.ToListAsync();

			return Json(areas);
		}


		public IActionResult InstallationGuide()
		{
			return View();
		}
		[HttpGet]
		public IActionResult BookInstallation()
		{
	        		var plans = _context.InternetPlans
	        .Select(p => new
	        {
	        	p.Id,
	        	Display =
	        		p.Category + " - " + p.PlanType + " - " + (p.PlanName ?? "N/A") +
	        		" (" + p.Price + " PKR / " + p.Validity + ")" +
	        		(p.Category == "Landline" && p.Rental != null ? " | Rental: " + p.Rental + " PKR" : "") +
	        		(p.LocalCallCharges != null ? " | Local: " + p.LocalCallCharges + "/min" : "") +
	        		(p.StdCalls != null ? " | STD: " + p.StdCalls + "/min" : "") +
	        		(p.SmsToMobiles != null ? " | SMS: " + p.SmsToMobiles + "/SMS" : "")
	        })
	        .ToList();

			ViewData["InternetPlans"] = new SelectList(plans, "Id", "Display");

			return View();
		}



		[HttpPost]
		public IActionResult BookInstallation(InstallationRequest model)
		{
			var customerId = HttpContext.Session.GetString("customer_session");

			if (string.IsNullOrEmpty(customerId))
			{
				TempData["InstallError"] = "Please log in to book an installation.";
				TempData.Remove("ReturnTo");
				TempData["OpenLoginModal"] = "true";
				TempData["ReturnTo"] = "BookInstallation";
				return RedirectToAction("BookInstallation");
			}
		

			if (ModelState.IsValid)
			{
				model.CustomerId = customerId;
				_context.InstallationRequests.Add(model);
				_context.SaveChanges();

				TempData["InstallSuccess"] = "Your installation request has been submitted!";
				return RedirectToAction("BookInstallation");
			}
			var plans = _context.InternetPlans
				.Select(p => new
				{
					p.Id,
					Display =
						p.Category + " - " + p.PlanType + " - " + (p.PlanName ?? "N/A") +
						" (" + p.Price + " PKR / " + p.Validity + ")" +
						(p.Category == "Landline" && p.Rental != null ? " | Rental: " + p.Rental + " PKR" : "") +
						(p.LocalCallCharges != null ? " | Local: " + p.LocalCallCharges + "/min" : "") +
						(p.StdCalls != null ? " | STD: " + p.StdCalls + "/min" : "") +
						(p.SmsToMobiles != null ? " | SMS: " + p.SmsToMobiles + "/SMS" : "")
				})
				.ToList();

			ViewData["InternetPlans"] = new SelectList(plans, "Id", "Display");

			return View(model);
		}


		public IActionResult EnterpriseSolution()
		{
			return View();
		}
		public IActionResult CorporateSupport()
		{
			return View();
		}

		public IActionResult FAQ()
		{
			var faqs = _context.FAQS.OrderBy(f => f.Id).ToList();
			return View(faqs);
		}
		public IActionResult CustomerFeedback()
		{
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> Submit(Feedback model, IFormFile ImagePath)
		{
			if (ModelState.IsValid)
			{
				string uniqueFileName = null;

				if (ImagePath != null && ImagePath.Length > 0)
				{
					string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
					uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(ImagePath.FileName);
					string filePath = Path.Combine(uploadsFolder, uniqueFileName);

					using (var stream = new FileStream(filePath, FileMode.Create))
					{
						await ImagePath.CopyToAsync(stream);
					}

					model.ImagePath = "/images/" + uniqueFileName;
				}
				else
				{
				
					model.ImagePath = "/images/default.png";
				}

				model.SubmittedAt = DateTime.Now;
				_context.Feedbacks.Add(model);
				await _context.SaveChangesAsync();
				
				
			
	
				TempData["SuccessMessage"] = "Thank you for your feedback!";
				ModelState.Clear();
				return View("CustomerFeedback", new Feedback());

			}

		
			return View("CustomerFeedback", model);
		}

	
		public IActionResult SubmitTicket()
		{
			return View();
		}

		[HttpPost]
		public IActionResult SubmitTicket(string subject, string description)
		{
			var customerId = HttpContext.Session.GetString("customer_session");

			if (string.IsNullOrEmpty(customerId))
			{
				TempData["TicketError"] = "Please log in to submit a support ticket.";
				TempData.Remove("ReturnTo");
				TempData["OpenLoginModal"] = "true";
				TempData["ReturnTo"] = "SubmitTicket";
				return RedirectToAction("SubmitTicket");
			}

			var ticket = new SupportTicket
			{
				Subject = subject,
				Description = description,
				CustomerId = customerId
			};

			_context.SupportTickets.Add(ticket);
			_context.SaveChanges();

			TempData["TicketSuccess"] = "Ticket submitted successfully!";
			return RedirectToAction("SubmitTicket");
		}

	}



}
