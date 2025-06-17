using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusMarketingSystem.Data;
using NexusMarketingSystem.Models;

namespace NexusMarketingSystem.Controllers
{
    public class EmployeeController : Controller
    {
		private readonly NexusDbContext _context;

		public EmployeeController(NexusDbContext context)
		{
			_context = context;
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Index()
		{
			Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
			Response.Headers["Pragma"] = "no-cache";
			Response.Headers["Expires"] = "0";

			string employee_session = HttpContext.Session.GetString("employee_session");
			if (employee_session != null)
			{
				var months = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun" };

				var installationData = _context.InstallationRequests
					.GroupBy(r => r.PreferredDate.Month)
					.Select(g => new { Month = g.Key, Count = g.Count() })
					.ToList();

				var supportData = _context.SupportTickets
					.GroupBy(t => t.CreatedAt.Month)
					.Select(g => new { Month = g.Key, Count = g.Count() })
					.ToList();

				var feedbackData = _context.Feedbacks
					.GroupBy(f => f.SubmittedAt.Month)
					.Select(g => new { Month = g.Key, Count = g.Count() })
					.ToList();

				var installCounts = new List<int>();
				var ticketCounts = new List<int>();
				var feedbackCounts = new List<int>();

				for (int i = 1; i <= 6; i++)
				{
					installCounts.Add(installationData.FirstOrDefault(m => m.Month == i)?.Count ?? 0);
					ticketCounts.Add(supportData.FirstOrDefault(m => m.Month == i)?.Count ?? 0);
					feedbackCounts.Add(feedbackData.FirstOrDefault(m => m.Month == i)?.Count ?? 0);
				}

				var viewModel = new EmployeeDashboardViewModel
				{
					TotalInstallationRequests = _context.InstallationRequests.Count(),
					ResolvedSupportTickets = _context.SupportTickets.Count(t => t.EmployeeStatus == "Resolved"),
					PendingSupportTickets = _context.SupportTickets.Count(t => t.EmployeeStatus == "Pending"),
					TotalFeedbacks = _context.Feedbacks.Count(),

					ChartLabels = months.ToList(),
					InstallationChartData = installCounts,
					SupportTicketChartData = ticketCounts,
					FeedbackChartData = feedbackCounts
				};

				return View(viewModel);
			}
			else
			{
				return RedirectToAction("Index", "Home");
			}
		}


		[HttpPost]
		public IActionResult AcceptRequest(int id)
		{
			var request = _context.InstallationRequests.Find(id);
			if (request != null)
			{
				request.EmployeeStatus = "Accepted";
				request.EmployeeRejectionReason = null;
				_context.SaveChanges();
			}
			return RedirectToAction("InstallationRequest");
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
		public IActionResult RejectRequest(int id, string reason)
		{
			var request = _context.InstallationRequests.Find(id);
			if (request != null)
			{
				request.EmployeeStatus = "Rejected";
				request.EmployeeRejectionReason = reason;
				_context.SaveChanges();
			}
			return RedirectToAction("InstallationRequest");
		}

		[HttpGet]
		public IActionResult SupportTickets()
		{
			var tickets = _context.SupportTickets.Include(t => t.Customer).ToList();
			return View(tickets);
		}

		[HttpPost]
		public IActionResult EmployeeRespondToTicket(int id, string response)
		{
			var ticket = _context.SupportTickets.FirstOrDefault(t => t.Id == id);
			if (ticket != null)
			{
				ticket.EmployeeResponse = response;
				ticket.EmployeeStatus = "Resolved";
				_context.SaveChanges();
			}

			return RedirectToAction("SupportTickets"); // Make sure this view exists in Employee folder
		}


		public IActionResult Logout()
		{
			HttpContext.Session.Remove("employee_session");
			return RedirectToAction("Index", "Home");
		}
	}
}
