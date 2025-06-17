
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexusMarketingSystem.Data;
using NexusMarketingSystem.Models;

namespace NexusMarketingSystem.Controllers;

public class HomeController : Controller
{
	private readonly ILogger<HomeController> _logger;
	private readonly NexusDbContext _context;

	
	public HomeController(ILogger<HomeController> logger, NexusDbContext context)
	{
		_logger = logger;
		_context = context;
	}

	[HttpPost]
	public IActionResult Register(string role, string email, string password, string confirmpassword,
							  string Firstname, string Lastname, string department,
							  string connection, string city, string address,
							  string contact, DateTime joiningdate)
	{
		if (role == "employee")
		{
			var existingEmployee = _context.Employees.FirstOrDefault(e => e.Email == email );
			if (existingEmployee != null)
			{
				TempData["message"] = "Employee already exists with this email.";
				return RedirectToAction("Index", "Home");
			}

			var employee = new Employee
			{
				Email = email,
				Password = password,
				ConfirmPassword = confirmpassword,
				Department = department,
				FirstName = Firstname,
				LastName = Lastname,
				PhoneNo = contact,
				JoiningDate = joiningdate
			};

			// Generate a unique employee number and EmployeeId
			int nextEmpNumber = _context.Employees.Count() + 1; // Ensure unique number
			string generatedEmpId = employee.GenerateEmployeeId(nextEmpNumber);

			// Ensure uniqueness of EmployeeId
			while (_context.Employees.Any(e => e.EmployeeId == generatedEmpId))
			{
				nextEmpNumber++;
				generatedEmpId = employee.GenerateEmployeeId(nextEmpNumber);
			}

			// Set the generated EmployeeId before adding the entity
			employee.EmployeeId = generatedEmpId;

			// Add employee to the context
			_context.Employees.Add(employee);
			_context.SaveChanges();

			TempData["successinfo"] = $"Employee registered successfully!<br/>Your Employee ID is {generatedEmpId}";
			return RedirectToAction("Index", "Home");

		}
		      
		else if (role == "customer")
		{
			var existingCustomer = _context.Customers.FirstOrDefault(c => c.Email == email);
			if (existingCustomer != null)
			{
				TempData["message"] = "Customer already exists with this email";
				return RedirectToAction("Index", "Home");
			}

			var customer = new Customer
			{
				FirstName = Firstname,
				LastName = Lastname,
				Email = email,
				Password = password,
				ConfirmPassword = confirmpassword,
				ConnectionType = connection,
				cityCode = city,
				PhoneNo = contact,
				Address = address,
				Status = "Active"
				// No need to manually assign CustomerId / AccountId / OrderId
			};

			// Generate unique CustomerId
			int nextCustomerNumber = _context.Customers.Count() + 1;
			string generatedCustomerId = $"C{nextCustomerNumber:D6}";

			// Ensure uniqueness of CustomerId
			while (_context.Customers.Any(c => c.CustomerId == generatedCustomerId))
			{
				nextCustomerNumber++;
				generatedCustomerId = $"C{nextCustomerNumber:D6}";
			}

			customer.CustomerId = generatedCustomerId;

			// Generate AccountId and OrderId using your own method
			customer.AccountId = customer.GenerateAccountId(connection, city, nextCustomerNumber);
			customer.OrderId = customer.GenerateOrderId(connection, nextCustomerNumber);



			_context.Customers.Add(customer);
			_context.SaveChanges();

			TempData["successinfo"] = $"Customer registered successfully!<br/>" +
						  $"Customer ID: {customer.CustomerId}<br/>" +
						  $"Account ID: {customer.AccountId}<br/>" +
						  $"Order ID: {customer.OrderId}";

		}


		return RedirectToAction("Index", "Home");
	}



	[HttpGet]
	public IActionResult Index()
	{
		var model = new HomeViewModel
		{
			PopularPlans = _context.InternetPlans.Where(p => p.IsPopular).ToList(),
			Feedbacks = _context.Feedbacks.ToList()
		};

		return View(model);

	}

	[HttpPost]
	public IActionResult Login(string role,string Firstname,string Lastname, string email, string password, string? ELemployeeid, string? ELdepartment, string? CLcustomerid, string? CLaccountid)
	{
		if (role == "admin")
		{
			var row = _context.Admin.FirstOrDefault(a => a.Email == email
			&& a.FirstName == Firstname &&
				a.LastName == Lastname );
			if (row != null && row.Password == password)
			{
				HttpContext.Session.SetString("admin_session", row.AdminId.ToString());
				HttpContext.Session.SetString("admin_name", row.FirstName); // ya row.FullName, jo column ka naam ho

				return RedirectToAction("Index", "Admin");
			}
			TempData["message"] = "Incorrect Admin Username or Password";
		}

		else if (role == "employee")
		{
		

			var row = _context.Employees.FirstOrDefault(a =>
			    a.FirstName == Firstname &&
			    a.LastName == Lastname &&
				a.Email == email &&
				a.Password == password &&
				a.EmployeeId == ELemployeeid &&
				a.Department == ELdepartment);

			if (row != null)
			{
				HttpContext.Session.SetString("employee_session", row.EmployeeId.ToString());
				return RedirectToAction("Index", "Employee");

			}
			TempData["message"] = "Incorrect Employee Username or Password";
		}
		else if (role == "customer")
		{
			var row = _context.Customers.FirstOrDefault(a =>
				a.FirstName == Firstname &&
				a.LastName == Lastname &&
				a.Email == email &&
				a.Password == password &&
				a.CustomerId == CLcustomerid &&
				a.AccountId == CLaccountid);

			if (row != null)
			{
				HttpContext.Session.SetString("customer_session", row.CustomerId.ToString());


				// ✅ Safely get and clear ReturnTo after reading
				string returnTo = TempData["ReturnTo"]?.ToString();
				TempData.Remove("ReturnTo"); // 👈 Clear it after reading

				if (!string.IsNullOrEmpty(returnTo))
				{
					if (returnTo == "SubmitTicket")
					{
						TempData["LoginSuccess"] = "Login successful! You can now submit your ticket.";
						return RedirectToAction("SubmitTicket", "Services");
					}
					else if (returnTo == "BookInstallation")
					{
						TempData["LoginSuccess"] = "Login successful! You can now book your installation.";
						return RedirectToAction("BookInstallation", "Services");
					}
				}

				return RedirectToAction("Index", "Customer");
			}

			TempData["message"] = "Incorrect Customer Username or Password.";
		}

		return View("Index"); // Show homepage with message
	}

	
	public IActionResult HelpCenter()
	{
		return View();
	}
	 
	[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
	public IActionResult Error()
	{
		return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
	}
}
