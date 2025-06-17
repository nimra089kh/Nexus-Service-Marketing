using System;
using System.ComponentModel.DataAnnotations;
namespace NexusMarketingSystem.Models
{
	public class Admin
	{   
		[Key]
		public string AdminId { get; set; } // Unique identifier for the admin

		[Required]
		[MaxLength(50)]
		public string FirstName { get; set; } // Admin's first name

		[Required]
		[MaxLength(50)]
		public string LastName { get; set; } // Admin's last name

		[Required]
		[EmailAddress]
		public string Email { get; set; } // Admin's email address

		[Required]
		[DataType(DataType.Password)]
		public string Password { get; set; } // Admin's password


	}
}