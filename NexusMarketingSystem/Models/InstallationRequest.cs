using NexusMarketingSystem.Models;
using System.ComponentModel.DataAnnotations.Schema;
namespace NexusMarketingSystem.Models
{
	public class InstallationRequest
	{
		public int Id { get; set; }

		public string FullName { get; set; }
		public string ContactNumber { get; set; }
		public string Email { get; set; }
		public string Address { get; set; }

		public DateTime PreferredDate { get; set; }
		public TimeSpan PreferredTime { get; set; }

		public int SelectedPlanId { get; set; }
		public string? Notes { get; set; }

		public DateTime RequestedAt { get; set; } = DateTime.Now;
		public string? CustomerId { get; set; }

		[ForeignKey("SelectedPlanId")]
		public InternetPlan? InternetPlan { get; set; }

		// Status fields
		public string AdminStatus { get; set; } = "Pending";
		public string? AdminRejectionReason { get; set; }

		public string EmployeeStatus { get; set; } = "Pending";
		public string? EmployeeRejectionReason { get; set; }


		public int? AdminId { get; set; }
		public int? AssignedEmployeeId { get; set; }
	}
}