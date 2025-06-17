using System.ComponentModel.DataAnnotations;

namespace NexusMarketingSystem.Models
{
	public class Feedback
	{
		public int Id { get; set; }

		[Required]
		public string Name { get; set; } = string.Empty;
		public string? Occupation { get; set; }

		[Required]
		public string? Comment { get; set; } = string.Empty;
		public string? ImagePath { get; set; }  // e.g., "~/images/rev1.png"
		public DateTime SubmittedAt { get; set; } = DateTime.Now;
	}

}
