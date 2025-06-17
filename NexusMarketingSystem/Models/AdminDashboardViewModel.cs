using NexusMarketingSystem.Models;

public class AdminDashboardViewModel
{
	public int TotalUsers { get; set; }
	public int TotalEmployees { get; set; }
	public int ActivePlans { get; set; }
	public int PendingInstallations { get; set; }
	public int OpenTickets { get; set; }
	public decimal TotalRevenue { get; set; }
	public int TotalFeedbacks { get; set; }

	public List<Customer> RecentCustomers { get; set; } = new();
	public List<SupportTicket> OpenSupportTickets { get; set; } = new();

	public List<string> RevenueLabels { get; set; } = new();
	public List<decimal> RevenueData { get; set; } = new();
	public int AcceptedInstallations { get; set; }
	public int RejectedInstallations { get; set; }
	



}
