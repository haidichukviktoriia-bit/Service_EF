using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Service.Data;
using Service.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        using var context = new ServiceDbContext();

            Console.WriteLine("Database is empty. Inserting initial data...");
            InsertInitialData(context);
            Console.WriteLine("Initial data inserted.\n");

        while (true)
        {
            Console.WriteLine("Choose an action:");
            Console.WriteLine("1 - Update CloseDate for reports without it");
            Console.WriteLine("2 - Delete reports with StatusId = 4");
            Console.WriteLine("3 - Re-insert / reset all data manually");
            Console.WriteLine("4 - Query 5: Unassigned Reports");
            Console.WriteLine("5 - Query 6: Reports with Categories");
            Console.WriteLine("6 - Query 7: Top 5 Categories");
            Console.WriteLine("7 - Query 8: Birthday Reports");
            Console.WriteLine("8 - Query 9: Users per Employee");
            Console.WriteLine("9 - Query 10: Full Report Info");
            Console.WriteLine("10 - Query 11: Hours to Complete Reports");
            Console.WriteLine("11 - Query 12: Assign Employee to Report");
            Console.WriteLine("0 - Exit");
            Console.Write("Enter choice: ");

            var input = Console.ReadLine();
            if (!int.TryParse(input, out int choice)) 
                continue;

            switch (choice)
            {
                case 0: 
                    return;
                case 1: 
                    UpdateReports(context); 
                    break;
                case 2: 
                    DeleteReports(context); 
                    break;
                case 3: 
                    ReInsertData(); 
                    break;
                case 4: 
                    UnassignedReports(context); 
                    break;
                case 5: 
                    ReportsWithCategories(context); 
                    break;
                case 6: 
                    Top5Categories(context); 
                    break;
                case 7: 
                    BirthdayReports(context); 
                    break;
                case 8: 
                    UsersPerEmployee(context); 
                    break;
                case 9: 
                    FullReportInfo(context); 
                    break;
                case 10:
                    HoursToCompleteReports(context);
                    break;
                case 11:
                    AssignEmployeeToReport(context);
                    break;
                default: 
                    Console.WriteLine("Invalid choice."); 
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void InsertInitialData(ServiceDbContext context)
    {
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        var departments = new List<Department>
        {
            new Department { Name = "Infrastructure" },
            new Department { Name = "Transport" },
            new Department { Name = "Environment" },
            new Department { Name = "Event Management" },
            new Department { Name = "Culture" },
            new Department { Name = "Security" },
            new Department { Name = "Health" },
            new Department { Name = "Education" },
            new Department { Name = "Sport" }
        };
        context.Departments.AddRange(departments);

        context.SaveChanges();

        var statuses = new List<Status>
        {
            new Status { Label = "Open" },
            new Status { Label = "In Progress" },
            new Status { Label = "Closed" },
            new Status { Label = "Cancelled" }
        };
        context.Statuses.AddRange(statuses);

        context.SaveChanges();

        var users = new List<User>
        {
            new User { Username="john_doe", Password="pass1", Name="John Doe", Birthdate=new DateTime(1990,5,12), Age=35, Email="john@mail.com" },
            new User { Username="anna_smith", Password="pass2", Name="Anna Smith", Birthdate=new DateTime(1985,3,1), Age=40, Email="anna@mail.com" },
            new User { Username="mike_jones", Password="pass3", Name="Mike Jones", Birthdate=new DateTime(1995,7,20), Age=30, Email="mike@mail.com" },
            new User { Username="lisa_white", Password="pass4", Name="Lisa White", Birthdate=new DateTime(2000,9,5), Age=25, Email="lisa@mail.com" },
            new User { Username="kate_brown", Password="pass5", Name="Kate Brown", Birthdate=new DateTime(1988,12,14), Age=37, Email="kate@mail.com" },
            new User { Username="tom_green", Password="pass6", Name="Tom Green", Birthdate=new DateTime(1992,6,3), Age=33, Email="tom@mail.com" }
        };
        context.Users.AddRange(users);

        context.SaveChanges();

        var employees = new List<Employee>
        {
            new Employee { FirstName="Marlo", LastName="O'Malley", Birthdate=new DateTime(1958,9,21), Age=67, DepartmentId=1 },
            new Employee { FirstName="Niki", LastName="Stanaghan", Birthdate=new DateTime(1969,11,26), Age=56, DepartmentId=4 },
            new Employee { FirstName="Ayrton", LastName="Senna", Birthdate=new DateTime(1960,3,21), Age=65, DepartmentId=9 },
            new Employee { FirstName="Ronnie", LastName="Peterson", Birthdate=new DateTime(1944,2,14), Age=81, DepartmentId=9 },
            new Employee { FirstName="Giovanna", LastName="Amati", Birthdate=new DateTime(1959,7,20), Age=66, DepartmentId=5 }
        };
        context.Employees.AddRange(employees);

        context.SaveChanges();

        var categories = new List<Category>
        {
            new Category { Name="Streetlight", DepartmentId=1 },
            new Category { Name="Road Repair", DepartmentId=1 },
            new Category { Name="Green Areas", DepartmentId=3 },
            new Category { Name="Event Planning", DepartmentId=4 },
            new Category { Name="Culture Events", DepartmentId=5 },
            new Category { Name="Sports Events", DepartmentId=4 },
            new Category { Name="Health Safety", DepartmentId=7 },
            new Category { Name="Education Programs", DepartmentId=8 },
            new Category { Name="Animal Care", DepartmentId=3 },
            new Category { Name="Security Issues", DepartmentId=6 },
            new Category { Name="Finance Audit", DepartmentId=2 },
            new Category { Name="Recycling", DepartmentId=3 },
            new Category { Name="Snow Removal", DepartmentId=3 },
            new Category { Name="Dangerous Trees", DepartmentId=3 }
        };
        context.Categories.AddRange(categories);

        context.SaveChanges();

        var reports = new List<Report>
        {
            new Report { CategoryId=1, StatusId=1, OpenDate=new DateTime(2023,4,13), Description="Stuck Road on Str.133", UserId=6, EmployeeId=null },
            new Report { CategoryId=6, StatusId=3, OpenDate=new DateTime(2025,9,5), CloseDate=new DateTime(2025,12,6), Description="Charity trail running", UserId=4, EmployeeId=5 },
            new Report { CategoryId=14, StatusId=2, OpenDate=new DateTime(2025,9,7), Description="Falling bricks on Str.58", UserId=5, EmployeeId=2 },
            new Report { CategoryId=4, StatusId=3, OpenDate=new DateTime(2021,7,3), CloseDate=new DateTime(2021,7,6), Description="Cut off streetlight on Str.11", UserId=1, EmployeeId=1 },
            new Report { CategoryId=3, StatusId=1, OpenDate=new DateTime(2022,12,14), Description="Art exhibition on July 24", UserId=5, EmployeeId=null },
            new Report { CategoryId=12, StatusId=1, OpenDate=new DateTime(2023,11,10), Description="Parked car on green area", UserId=4, EmployeeId=3 },
            new Report { CategoryId=13, StatusId=4, OpenDate=new DateTime(2025,6,20), Description="246 kg plastic for recycling", UserId=1, EmployeeId=2 },
            new Report { CategoryId=12, StatusId=1, OpenDate=new DateTime(2024,12,1), Description="Plastic bags cleanup", UserId=2, EmployeeId=2 },
            new Report { CategoryId=12, StatusId=2, OpenDate=new DateTime(2024,1,10), Description="Recycling bins installed", UserId=3, EmployeeId=3 },
            new Report { CategoryId=3, StatusId=3, OpenDate=new DateTime(2023,3,15), Description="City park maintenance", UserId=1, EmployeeId=1 }
        };
        context.Reports.AddRange(reports);

        context.SaveChanges();
    }

    private static void UpdateReports(ServiceDbContext context)
    {
        var reports = context.Reports.Where(r => r.CloseDate == null).ToList();
        foreach (var r in reports) 
            r.CloseDate = DateTime.Now;

        context.SaveChanges();
        Console.WriteLine("CloseDate updated for reports without it.");
    }

    private static void DeleteReports(ServiceDbContext context)
    {
        var reports = context.Reports.Where(r => r.StatusId == 4).ToList();
        context.Reports.RemoveRange(reports);
        context.SaveChanges();
        Console.WriteLine("Reports with StatusId = 4 deleted.");
    }

    private static void ReInsertData()
    {
        using var context = new ServiceDbContext();
        Console.WriteLine("Re-inserting all data...");
        InsertInitialData(context);
        Console.WriteLine("All data reset completed.");
    }

    private static void UnassignedReports(ServiceDbContext context)
    {
        var results = context.Reports
            .Where(r => r.EmployeeId == null)
            .OrderBy(r => r.OpenDate)
            .ThenBy(r => r.Description)
            .Select(r => new { r.Description, OpenDate = r.OpenDate.ToString("dd-MM-yyyy") })
            .ToList();

        Console.WriteLine("{0,-35} {1,-12}", "Description", "OpenDate");
        foreach (var r in results)
            Console.WriteLine("{0,-35} {1,-12}", r.Description, r.OpenDate);
    }

    private static void ReportsWithCategories(ServiceDbContext context)
    {
        var results = context.Reports
            .Include(r => r.Category)
            .Where(r => r.Category != null)
            .OrderBy(r => r.Description)
            .ThenBy(r => r.Category.Name)
            .Select(r => new { r.Description, CategoryName = r.Category.Name })
            .ToList();

        Console.WriteLine("{0,-35} {1,-20}", "Description", "CategoryName");
        foreach (var r in results)
            Console.WriteLine("{0,-35} {1,-20}", r.Description, r.CategoryName);
    }

    private static void Top5Categories(ServiceDbContext context)
    {
        var results = context.Reports
            .Include(r => r.Category)
            .GroupBy(r => r.Category.Name)
            .Select(g => new { CategoryName = g.Key, ReportsCount = g.Count() })
            .OrderByDescending(r => r.ReportsCount)
            .ThenBy(r => r.CategoryName)
            .Take(5)
            .ToList();

        Console.WriteLine("{0,-20} {1,12}", "CategoryName", "ReportsCount");
        foreach (var r in results)
            Console.WriteLine("{0,-20} {1,12}", r.CategoryName, r.ReportsCount);
    }

    private static void BirthdayReports(ServiceDbContext context)
    {
        var results = context.Reports
            .Include(r => r.User)
            .Include(r => r.Category)
            .Where(r => r.User.Birthdate != null &&
                        r.OpenDate.Day == r.User.Birthdate.Value.Day &&
                        r.OpenDate.Month == r.User.Birthdate.Value.Month)
            .OrderBy(r => r.User.Name)
            .ThenBy(r => r.Category.Name)
            .Select(r => new { r.User.Username, CategoryName = r.Category.Name })
            .ToList();

        Console.WriteLine("{0,-15} {1,-20}", "Username", "CategoryName");
        foreach (var r in results)
            Console.WriteLine("{0,-15} {1,-20}", r.Username, r.CategoryName);
    }

    private static void UsersPerEmployee(ServiceDbContext context)
    {
        var allReports = context.Reports.ToList();

        var results = context.Employees
            .AsEnumerable()
            .Select(e => new
            {
                FullName = $"{e.FirstName} {e.LastName}",
                UsersCount = allReports
                    .Where(r => r.EmployeeId == e.Id)
                    .Select(r => r.UserId)
                    .Distinct()
                    .Count()
            })
            .OrderByDescending(e => e.UsersCount)
            .ThenBy(e => e.FullName)
            .ToList();

        Console.WriteLine("{0,-25} {1,12}", "FullName", "UsersCount");
        foreach (var r in results)
            Console.WriteLine("{0,-25} {1,12}", r.FullName, r.UsersCount);
    }

    private static void FullReportInfo(ServiceDbContext context)
    {
        var results = context.Reports
            .Include(r => r.Employee)
            .ThenInclude(e => e.Department)
            .Include(r => r.Category)
            .Include(r => r.Status)
            .Include(r => r.User)
            .AsEnumerable()
            .Select(r => new
            {
                EmployeeFirstName = r.Employee != null ? r.Employee.FirstName : "None",
                EmployeeLastName = r.Employee != null ? r.Employee.LastName : "None",
                Employee = r.Employee != null ? $"{r.Employee.FirstName} {r.Employee.LastName}" : "None",
                Department = r.Employee != null && r.Employee.Department != null ? r.Employee.Department.Name : "None",
                Category = r.Category != null ? r.Category.Name : "None",
                Description = r.Description != null ? r.Description : "None",
                OpenDate = r.OpenDate.ToString("dd.MM.yyyy"),
                Status = r.Status != null ? r.Status.Label : "None",
                User = r.User != null ? r.User.Name : "None"
            })
            .OrderByDescending(r => r.EmployeeFirstName)
            .ThenByDescending(r => r.EmployeeLastName)
            .ThenBy(r => r.Department)
            .ThenBy(r => r.Category)
            .ThenBy(r => r.Description)
            .ThenBy(r => r.OpenDate)
            .ThenBy(r => r.Status)
            .ThenBy(r => r.User)
            .ToList();

        Console.WriteLine("{0,-20} {1,-20} {2,-20} {3,-35} {4,-12} {5,-12} {6,-15}",
            "Employee", "Department", "Category", "Description", "OpenDate", "Status", "User");

        foreach (var r in results)
        {
            Console.WriteLine("{0,-20} {1,-20} {2,-20} {3,-35} {4,-12} {5,-12} {6,-15}",
                r.Employee, r.Department, r.Category, r.Description, r.OpenDate, r.Status, r.User);
        }
    }

    private static void HoursToCompleteReports(ServiceDbContext context)
    {
        var results = context.Reports
            .Select(r => new
            {
                r.Description,
                TotalHours = HoursToComplete(r.OpenDate, r.CloseDate)
            })
            .ToList();

        Console.WriteLine("{0,-35} {1,12}", "Description", "TotalHours");
        foreach (var r in results)
            Console.WriteLine("{0,-35} {1,12}", r.Description, r.TotalHours);
    }

    private static double HoursToComplete(DateTime? start, DateTime? end)
    {
        if (!start.HasValue || !end.HasValue)
            return 0;
        return (end.Value - start.Value).TotalHours;
    }

    private static void AssignEmployeeToReport(ServiceDbContext context)
    {
        Console.Write("Enter EmployeeId: ");
        if (!int.TryParse(Console.ReadLine(), out int employeeId)) 
            return;

        Console.Write("Enter ReportId: ");
        if (!int.TryParse(Console.ReadLine(), out int reportId)) 
            return;

        var employee = context.Employees.Include(e => e.Department).FirstOrDefault(e => e.Id == employeeId);
        var report = context.Reports.Include(r => r.Category).FirstOrDefault(r => r.Id == reportId);

        if (employee == null || report == null)
        {
            Console.WriteLine("Employee or Report not found!");
            return;
        }

        if (employee.DepartmentId != report.Category.DepartmentId)
        {
            Console.WriteLine("Employee doesn't belong to the appropriate department!");
            return;
        }

        report.EmployeeId = employee.Id;
        context.SaveChanges();
        Console.WriteLine($"Employee {employee.FirstName} {employee.LastName} assigned to report '{report.Description}' successfully.");
    }
}
