using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NexusMarketingSystem.Models
{
	public class Customer
	{
	
		[Key]
		public string CustomerId { get; set; }

		[Required]
		[MaxLength(50)]
		public string FirstName { get; set; }

		[Required]
		[MaxLength(50)]
		public string LastName { get; set; }

		[Required]
		[EmailAddress]
		public string Email { get; set; }

		[Required]
		[MaxLength(100)]
		public string Address { get; set; }
		[Required]
		[DataType(DataType.Password)]
		public string Password { get; set; }

		[Required]
		[DataType(DataType.Password)]
		public string ConfirmPassword { get; set; }

		[Required]
		public string ConnectionType { get; set; } // Dial-Up, Broadband, Landline

		[Required]
		public string AccountId { get; set; } // Unique 16-digit code

		[Required]
		public string OrderId { get; set; } // Unique 11-digit code
		[Required]
		[Phone]
		public string PhoneNo { get; set; } // Employee's phone number
		[Required]
		public string Status { get; set; } // Active, Temporarily Inactive, Permanently Inactive

		[Required]
		public string cityCode { get; set; }
		public int? InternetPlanId { get; set; } // Foreign Key
		public InternetPlan SubscriptionPlan { get; set; } // Navigation Property


		public string GenerateCustomerId(int uniqueNumber)
		{
			// Format the unique number to be 6 digits
			string customerId = $"C{uniqueNumber:D6}"; // Prefix 'C' followed by a 6-digit number
			return customerId;
		}
		// Method to generate Account ID
		public string GenerateAccountId(string connectionType, string cityCode, int serialNumber)
		{
			// Connection type: D, B, T
			string connectionPrefix = connectionType switch
			{
				"Dial Up" => "D",
				"Broadband" => "B",
				"Telephone" => "T",
				_ => throw new ArgumentException("Invalid connection type")
			};

			// Format the serial number to be 12 digits
			string serialNumberFormatted = serialNumber.ToString("D12");

			// Construct the Account ID
			AccountId = $"{connectionPrefix}{cityCode}{serialNumberFormatted}";
			return AccountId;
		}

		// Method to generate Order ID
		public string GenerateOrderId(string connectionType, int orderNumber)
		{
			// Connection type: D, B, T
			string connectionPrefix = connectionType switch
			{
				"Dial Up" => "D",
				"Broadband" => "B",
				"Telephone" => "T",
				_ => throw new ArgumentException("Invalid connection type")
			};

			// Format the order number to be 10 digits
			string orderNumberFormatted = orderNumber.ToString("D10");

			// Construct the Order ID
			OrderId = $"{connectionPrefix}{orderNumberFormatted}";
			return OrderId;
		}
	}
}

