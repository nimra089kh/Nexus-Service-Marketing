using Microsoft.EntityFrameworkCore;
using NexusMarketingSystem.Models;
using System.Linq;

namespace NexusMarketingSystem.Data
{
	public class NexusDbContext : DbContext
	{
		public NexusDbContext(DbContextOptions<NexusDbContext> options) : base(options)
		{ }

		public DbSet<Employee> Employees { get; set; }
		public DbSet<Admin> Admin { get; set; }
		public DbSet<Customer> Customers { get; set; }

 
		public DbSet<Feedback> Feedbacks { get; set; }
		public DbSet<FAQ> FAQS { get; set; }
		public DbSet<InternetPlan> InternetPlans { get; set; }
	
			public DbSet<ServiceArea> ServiceAreas { get; set; }
			public DbSet<ServiceTag> ServiceTags { get; set; }
		public DbSet<SupportTicket> SupportTickets { get; set; }
		public DbSet<InstallationRequest> InstallationRequests { get; set; }


		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// 🔹 Relationship: ServiceArea ↔ ServiceTag (One-to-Many)
			modelBuilder.Entity<ServiceArea>()
				.HasMany(sa => sa.Services)
				.WithOne(st => st.ServiceArea)
				.HasForeignKey(st => st.ServiceAreaId);

			// 🔹 Seed Feedback Data
			modelBuilder.Entity<Feedback>().HasData(
				new Feedback { Id = 1, Name = "Sophia Carter", Occupation = "Small Business Owner", Comment = "Nexus Service provides exceptional internet speed and reliability. It has significantly improved my business operations!", ImagePath = "/images/rev1.png" },
				new Feedback { Id = 2, Name = "Liam Anderson", Occupation = "Freelance Web Developer", Comment = "I rely on stable internet for my work, and Nexus has never let me down. Their customer support is also top-notch!", ImagePath = "/images/rev2.png" },
				new Feedback { Id = 3, Name = "Olivia Roberts", Occupation = "Remote Worker", Comment = "Fast, uninterrupted internet at a reasonable price—Nexus is the best ISP I’ve used so far!", ImagePath = "/images/rev3.png" },
				new Feedback { Id = 4, Name = "Noah Johnson", Occupation = "Gamer & Streamer", Comment = "Low latency and high-speed internet make gaming a smooth experience. I highly recommend Nexus for gamers!", ImagePath = "/images/rev4.png" },
				new Feedback { Id = 5, Name = "Ethan White", Occupation = "Tech Enthusiast", Comment = "From installation to daily use, Nexus provides a hassle-free experience. Highly satisfied with their services!", ImagePath = "/images/rev5.png" },
				new Feedback { Id = 6, Name = "Emma Williams", Occupation = "Student", Comment = "Online classes and research require a stable connection, and Nexus delivers! I never have to worry about slow speeds during lectures.", ImagePath = "/images/rev6.png" },
				new Feedback { Id = 7, Name = "Mason Smith", Occupation = "IT Consultant", Comment = "Nexus offers reliable business plans that ensure smooth operations. Their fiber-optic service is a game-changer!", ImagePath = "/images/rev7.png" },
				new Feedback { Id = 8, Name = "Ava Brown", Occupation = "Social Media Manager", Comment = "Managing multiple platforms requires a seamless connection, and Nexus makes it possible. No lag, no delays!", ImagePath = "/images/rev8.png" }
			);
		}



		public override int SaveChanges()
		{
			// AUTO-GENERATE CUSTOMER ID
			var newCustomers = ChangeTracker.Entries<Customer>()
				.Where(e => e.State == EntityState.Added && string.IsNullOrEmpty(e.Entity.CustomerId));

			foreach (var entry in newCustomers)
			{
				var lastCustomer = Customers
					.OrderByDescending(c => c.CustomerId)
					.FirstOrDefault();

				int nextCustomerNumber = 1;
				if (lastCustomer != null &&
					int.TryParse(lastCustomer.CustomerId.Substring(1), out int lastNumber))
				{
					nextCustomerNumber = lastNumber + 1;
				}

				entry.Entity.CustomerId = $"C{nextCustomerNumber:D6}";
				entry.Entity.AccountId = entry.Entity.GenerateAccountId(entry.Entity.ConnectionType, entry.Entity.cityCode, nextCustomerNumber);
				entry.Entity.OrderId = entry.Entity.GenerateOrderId(entry.Entity.ConnectionType, nextCustomerNumber);
			}

			// AUTO-GENERATE EMPLOYEE ID
			var newEmployees = ChangeTracker.Entries<Employee>()
				.Where(e => e.State == EntityState.Added && string.IsNullOrEmpty(e.Entity.EmployeeId));

			foreach (var entry in newEmployees)
			{
				// Generate EmployeeId before adding the entity
				int nextEmpNumber = Employees.Count() + 1; // Ensure unique number
				string generatedId = entry.Entity.GenerateEmployeeId(nextEmpNumber);

				// Ensure the generated EmployeeId is unique
				while (Employees.Any(e => e.EmployeeId == generatedId))
				{
					nextEmpNumber++;
					generatedId = entry.Entity.GenerateEmployeeId(nextEmpNumber);
				}

				// Assign the generated EmployeeId
				entry.Entity.EmployeeId = generatedId;
			}

			// Proceed with saving changes
			return base.SaveChanges();
		}
	}
}
