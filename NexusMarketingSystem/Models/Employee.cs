using System;
using System.ComponentModel.DataAnnotations;
namespace NexusMarketingSystem.Models
{
	public class Employee
	{
		[Key]
		public string EmployeeId { get; set; } // Unique identifier for the employee

		[Required]
		[MaxLength(50)]
		public string FirstName { get; set; } // Employee's first name

		[Required]
		[MaxLength(50)]
		public string LastName { get; set; } // Employee's last name

		[Required]
		[EmailAddress]
		public string Email { get; set; } // Employee's email address

		[Required]
		[DataType(DataType.Password)]
		public string Password { get; set; } // Employee's password


		[Required]
		[DataType(DataType.Password)]
		public string ConfirmPassword { get; set; }

		[Required]
		[Phone]
		public string PhoneNo { get; set; } // Employee's phone number

		[Required]
		[MaxLength(50)]
		public string Department { get; set; } // Department the employee belongs to

		[Required]
		[DataType(DataType.Date)]
		public DateTime JoiningDate { get; set; } // Date the employee joined the organization

		public string GenerateEmployeeId(int uniqueNumber)
		{
			// Map department names to codes
			string departmentCode = Department switch
			{
				"Retail Store" => "RS",
				"Technical" => "IT",
				"Accounts" => "AC",
				// Add more departments as needed
				_ => "OT" // Other
			};

			// Format the unique number to be 4 digits
			string employeeId = $"E{departmentCode}{uniqueNumber:D4}"; // Prefix 'E', department code, followed by a 4-digit number
			return employeeId;
		}
	}
}