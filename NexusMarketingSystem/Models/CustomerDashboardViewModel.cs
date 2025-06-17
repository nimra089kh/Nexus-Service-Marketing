namespace NexusMarketingSystem.Models
{
	public class CustomerDashboardViewModel
	{


		public string FullName { get; set; }
		public string Email { get; set; }
		public string CustomerId { get; set; }  
		public string AccountId { get; set; }   
		public string PhoneNo { get; set; }     
		public string Address { get; set; }

		public string PlanName { get; set; }
		public string PlanType { get; set; }
		public string Category { get; set; }
		public decimal? PlanPrice { get; set; }


		public List<InstallationRequest> InstallationRequests { get; set; }
		public Customer Customer { get; set; }
		public bool IsApprovedPlan { get; set; }  // Add this to your ViewModel
		public string Subject { get; set; }
		public string Description { get; set; }
		public DateTime CreatedAt { get; set; }

		public string AdminResponse { get; set; }
		public string AdminStatus { get; set; }

		public string EmployeeResponse { get; set; }
		public string EmployeeStatus { get; set; }
	}
}
