namespace NexusMarketingSystem.Models
{
	public class ServiceAreaViewModel
	{

		public ServiceArea CurrentArea { get; set; } = new ServiceArea();
		public List<ServiceArea> AllAreas { get; set; } = new List<ServiceArea>();
	}
}
