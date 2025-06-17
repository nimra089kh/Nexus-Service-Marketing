using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusMarketingSystem.Data;
using NexusMarketingSystem.Models;

namespace NexusMarketingSystem.Controllers
{
	public class CustomerController : Controller
	{
		private readonly NexusDbContext _context;

		public CustomerController(NexusDbContext context)
		{
			_context = context;
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Index()
		{
			Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
			Response.Headers["Pragma"] = "no-cache";
			Response.Headers["Expires"] = "0";

			string customerId = HttpContext.Session.GetString("customer_session");

			if (!string.IsNullOrEmpty(customerId))
			{
				var customer = _context.Customers
					.Include(c => c.SubscriptionPlan)
					.FirstOrDefault(c => c.CustomerId == customerId);

				if (customer == null)
				{
					return RedirectToAction("Index", "Home");
				}

				// Get Approved Installation Plan if available
				var approvedPlan = _context.InstallationRequests
					.Include(r => r.InternetPlan)
					.Where(r => r.CustomerId == customerId &&
								r.AdminStatus == "Accepted" &&
								r.EmployeeStatus == "Accepted")
					.OrderByDescending(r => r.RequestedAt)
					.Select(r => r.InternetPlan)
					.FirstOrDefault();

				var selectedPlan = approvedPlan ?? customer.SubscriptionPlan;

				var viewModel = new CustomerDashboardViewModel
				{
					FullName = customer.FirstName + " " + customer.LastName,
					Email = customer.Email,
					CustomerId = customer.CustomerId.ToString(),
					AccountId = customer.AccountId,
					PhoneNo = customer.PhoneNo,
					Address = customer.Address,
					PlanName = selectedPlan?.PlanName ?? "No Plan",
					PlanType = selectedPlan?.PlanType ?? "N/A",
					Category = selectedPlan?.Category ?? "N/A",
					PlanPrice = selectedPlan?.Price ?? 0,
					IsApprovedPlan = approvedPlan != null // new flag to identify source
				};

				return View(viewModel);
			}
			else
			{
				return RedirectToAction("Index", "Home");
			}
		}
		public IActionResult InstallationRequest()
		{
			var customerId = HttpContext.Session.GetString("customer_session");
			if (string.IsNullOrEmpty(customerId))
			{
				return RedirectToAction("Index", "Home");
			}

			var requests = _context.InstallationRequests
				.Where(r => r.CustomerId == customerId)
				.OrderByDescending(r => r.RequestedAt)
				.ToList();

			return View(requests);
		}
		public IActionResult CustomerPlan()
{
    var customerId = HttpContext.Session.GetString("customer_session");
    if (string.IsNullOrEmpty(customerId))
    {
        return RedirectToAction("Index", "Home");
    }

    var approvedPlans = _context.InstallationRequests
        .Include(r => r.InternetPlan)
        .Where(r => r.CustomerId == customerId &&
                    r.AdminStatus == "Accepted" &&
                    r.EmployeeStatus == "Accepted")
        .OrderByDescending(r => r.RequestedAt)
        .ToList();

    return View(approvedPlans);
}
		public IActionResult Support()
		{
			string customerId = HttpContext.Session.GetString("customer_session");

			if (string.IsNullOrEmpty(customerId))
			{
				return RedirectToAction("Index", "Home");
			}

			var tickets = _context.SupportTickets
				.Where(t => t.CustomerId == customerId)
				.OrderByDescending(t => t.CreatedAt)
				.Select(t => new CustomerDashboardViewModel
				{
					Subject = t.Subject,
					Description = t.Description,
					CreatedAt = t.CreatedAt,
					AdminResponse = t.AdminResponse,
					AdminStatus = t.AdminStatus,
					EmployeeResponse = t.EmployeeResponse,
					EmployeeStatus = t.EmployeeStatus
				})
				.ToList();

			return View(tickets);
		}


		public IActionResult Logout()
		{
			HttpContext.Session.Remove("customer_session");
			return RedirectToAction("Index", "Home");
		}
	}
}
