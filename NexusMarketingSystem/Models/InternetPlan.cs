using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace NexusMarketingSystem.Models
{
	public class InternetPlan
	{
		public int Id { get; set; }
		public string Category { get; set; } // Dialup, Broadband, Landline
		public string PlanType { get; set; } // Hourly Basis, Unlimited etc.
		public string PlanName { get; set; } // 10 Hrs, Monthly etc.
		public decimal? Price { get; set; }
		public string Validity { get; set; } // 1 Month, 3 Months etc.
		public decimal? CostPerMonth
		{
			get
			{
				if (Validity == null || Price == null)
					return null;

				if (Validity.Contains("3"))
					return Math.Round(Price.Value / 3, 2);
				if (Validity.Contains("6"))
					return Math.Round(Price.Value / 6, 2);

				return Price.Value;
			}
		}

		public decimal? Rental { get; set; }
		public decimal? LocalCallCharges { get; set; }
		public decimal? StdCalls { get; set; }
		public decimal? SmsToMobiles { get; set; }
		public bool IsPopular { get; set; } = false;

		[ValidateNever]
		public ICollection<InstallationRequest> InstallationRequests { get; set; }
	}

}
