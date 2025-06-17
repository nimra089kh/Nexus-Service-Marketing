using NexusMarketingSystem.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

public class SupportTicket
{
	public int Id { get; set; }

	[Required]
	public string Subject { get; set; }

	public string Description { get; set; }

	public DateTime CreatedAt { get; set; } = DateTime.Now;

	[Required]
	public string CustomerId { get; set; }

	[ForeignKey("CustomerId")]
	public Customer Customer { get; set; }

	// Admin-side response
	public string? AdminResponse { get; set; }
	public string AdminStatus { get; set; } = "Pending";

	// Employee-side response
	public string? EmployeeResponse { get; set; }
	public string EmployeeStatus { get; set; } = "Pending";
}
