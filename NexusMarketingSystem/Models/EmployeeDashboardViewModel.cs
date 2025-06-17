namespace NexusMarketingSystem.Models
{
	public class EmployeeDashboardViewModel
	{
		public int TotalInstallationRequests { get; set; }
		public int ResolvedSupportTickets { get; set; }
		public int PendingSupportTickets { get; set; }
		public int TotalFeedbacks { get; set; }

		public List<string> ChartLabels { get; set; } // e.g. ["Jan", "Feb", ...]
		public List<int> InstallationChartData { get; set; }
		public List<int> SupportTicketChartData { get; set; }
		public List<int> FeedbackChartData { get; set; }
	}


}
