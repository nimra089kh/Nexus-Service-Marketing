using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusMarketingSystem.Data;
using NexusMarketingSystem.Models;

namespace NexusMarketingSystem.Controllers
{
	public class AdminController : Controller

	{
		private readonly NexusDbContext _context;

		public AdminController(NexusDbContext context)
		{
			_context = context;
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Index()
		{
			Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
			Response.Headers["Pragma"] = "no-cache";
			Response.Headers["Expires"] = "0";

			string admin_session = HttpContext.Session.GetString("admin_session");
			if (admin_session != null)
			{
			var monthlyInstallations = _context.InstallationRequests
    .Where(i => i.AdminStatus == "Accepted")
	.AsEnumerable() 
    .GroupBy(i => new { i.PreferredDate.Year, i.PreferredDate.Month })
    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
    .ToList();


				ViewBag.PendingTickets = _context.SupportTickets.Count(t => t.AdminStatus == "Pending");
				ViewBag.ResolvedTickets = _context.SupportTickets.Count(t => t.AdminStatus == "Resolved");


				// Step 2: Create and populate the view model
				var dashboardVM = new AdminDashboardViewModel
				{
					TotalUsers = _context.Customers.Count(),
					TotalEmployees = _context.Employees.Count(),
					ActivePlans = _context.InternetPlans.Count(),
					TotalFeedbacks = _context.Feedbacks.Count(),
					PendingInstallations = _context.InstallationRequests.Count(r => r.AdminStatus == "Pending"),
					AcceptedInstallations = _context.InstallationRequests.Count(i => i.AdminStatus == "Accepted"),
					RejectedInstallations = _context.InstallationRequests.Count(i => i.AdminStatus == "Rejected"),



					RevenueLabels = monthlyInstallations
						.Select(g => new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"))
						.ToList(),

					RevenueData = monthlyInstallations
						.Select(g => (decimal)g.Count())
						.ToList()


				};

				return View(dashboardVM);
			}
		
			else
			{
				return RedirectToAction("Index", "Home");
			}

		}


		// InternetPlans
		public async Task<IActionResult> InternetPlans()
		{
			var plans = await _context.InternetPlans.ToListAsync();
			return View(plans);
		}

		[HttpPost]
		public async Task<IActionResult> AddInternetPlan(InternetPlan plan)
		{
			if (ModelState.IsValid)
			{
				_context.InternetPlans.Add(plan);
				await _context.SaveChangesAsync();
			}
			return RedirectToAction("InternetPlans");
		}

		[HttpPost]
		public async Task<IActionResult> UpdateInternetPlan(InternetPlan plan)
		{
			if (ModelState.IsValid)
			{
				_context.InternetPlans.Update(plan);
				await _context.SaveChangesAsync();
			}
			return RedirectToAction("InternetPlans");
		}

		[HttpPost]
		public async Task<IActionResult> DeleteInternetPlan(int id)
		{
			var plan = await _context.InternetPlans.FindAsync(id);
			if (plan != null)
			{
				_context.InternetPlans.Remove(plan);
				await _context.SaveChangesAsync();
			}
			return RedirectToAction("InternetPlans");
		}




		//coverage area
		public IActionResult ServiceAreas(int? id)
		{
			var model = new ServiceAreaViewModel
			{
				AllAreas = _context.ServiceAreas.Include(s => s.Services).ToList(),
				CurrentArea = id.HasValue
					? _context.ServiceAreas.Include(s => s.Services).FirstOrDefault(s => s.Id == id)
					: new ServiceArea()
			};

			return View("CoverageArea", model); 
		}

		[HttpPost]
		public IActionResult Save(ServiceAreaViewModel viewModel)
		{
			if (!ModelState.IsValid)
			{
				viewModel.AllAreas = _context.ServiceAreas.Include(s => s.Services).ToList();
				return View("CoverageArea", viewModel);
			}

			var area = viewModel.CurrentArea;

			if (area.Id == 0)
				_context.ServiceAreas.Add(area);
			else
				_context.ServiceAreas.Update(area);

			_context.SaveChanges();
			return RedirectToAction("ServiceAreas");
		}


		[HttpPost]
		public IActionResult Delete(int id)
		{
			var area = _context.ServiceAreas.Include(s => s.Services).FirstOrDefault(s => s.Id == id);
			if (area != null)
			{
				_context.ServiceTags.RemoveRange(area.Services);
				_context.ServiceAreas.Remove(area);
				_context.SaveChanges();
			}
			return RedirectToAction("ServiceAreas");
		}

		[HttpPost]
		public IActionResult AddTag(int areaId, string tagName)
		{
			if (!string.IsNullOrWhiteSpace(tagName))
			{
				var tag = new ServiceTag { Name = tagName, ServiceAreaId = areaId };
				_context.ServiceTags.Add(tag);
				_context.SaveChanges();
			}
			return RedirectToAction("ServiceAreas", new { id = areaId });
		}

		[HttpPost]
		public IActionResult DeleteTag(int tagId, int areaId)
		{
			var tag = _context.ServiceTags.FirstOrDefault(t => t.Id == tagId);
			if (tag != null)
			{
				_context.ServiceTags.Remove(tag);
				_context.SaveChanges();
			}
			return RedirectToAction("ServiceAreas", new { id = areaId });
		}
		[HttpGet]
		public IActionResult SupportTickets()
		{
			var tickets = _context.SupportTickets.Include(t => t.Customer).ToList();
			return View(tickets);
		}

		[HttpPost]
		public IActionResult RespondToTicket(int id, string response)
		{
			var ticket = _context.SupportTickets.FirstOrDefault(t => t.Id == id);
			if (ticket != null)
			{
				ticket.AdminResponse = response;
				ticket.AdminStatus = "Resolved";
				_context.SaveChanges();
			}

			return RedirectToAction("SupportTickets");
		}

		public IActionResult InstallationRequest()
		{
			var requests = _context.InstallationRequests
				.Include(r => r.InternetPlan) 
				.OrderByDescending(r => r.RequestedAt)
				.ToList();

			return View(requests);
		}

		[HttpPost]
		public IActionResult AcceptRequest(int id)
		{
			var request = _context.InstallationRequests.Find(id);
			if (request != null)
			{
				request.AdminStatus = "Accepted";
				_context.SaveChanges();
			}
			return RedirectToAction("InstallationRequest");
		}

		// Reject Request
		[HttpPost]
		public IActionResult RejectRequest(int id, string reason)
		{
			var request = _context.InstallationRequests.Find(id);
			if (request != null)
			{
				request.AdminStatus = "Rejected";
				request.AdminRejectionReason = reason;
				_context.SaveChanges();
			}
			return RedirectToAction("InstallationRequest");
		}

		public IActionResult Logout()
		{
			HttpContext.Session.Remove("admin_session");
			return RedirectToAction("Index", "Home"); 
		}

		}
}

