using System.ComponentModel.DataAnnotations;

namespace NexusMarketingSystem.Models
{
	public class ServiceArea
	{
		[Key]
		public int Id { get; set; }

		[Required]
		public string City { get; set; }

		public double Lat { get; set; }   
		public double Lng { get; set; }  

		public List<ServiceTag> Services { get; set; } = new List<ServiceTag>();
	}

	public class ServiceTag
	{
		[Key]
		public int Id { get; set; }

		[Required]
		public string Name { get; set; } 


		
		public int ServiceAreaId { get; set; }
		public ServiceArea ServiceArea { get; set; }
	}

}
