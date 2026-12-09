using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Context
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndUsers(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
            var context = serviceProvider.GetRequiredService<websiteContext>();

            string[] roles = { "Admin", "Employee", "Manager" };

            // Create roles
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Create admin user (example)
            var adminEmail = "AdminTest@Admin.com";
            var adminPassword = "Admin@12345";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new User
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "Admin",
                    LastName = "Test"
                };
                var r = await userManager.CreateAsync(adminUser, adminPassword);
                if (r.Succeeded) await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            //// If employees table empty -> seed employees and create matching users
            //if (!context.Employees.Any())
            //{
            //    var managers = new List<Employee>
            //    {
            //        new Employee { FirstName = "Ahmed", LastName = "Ali", Salary = 20000, DepartmentId = 1, IsManager = true },
            //        new Employee { FirstName = "Sara", LastName = "Hassan", Salary = 19500, DepartmentId = 2, IsManager = true },
            //        new Employee { FirstName = "Omar", LastName = "Khaled", Salary = 21000, DepartmentId = 3, IsManager = true },

            //        };






            //    if (!context.Employees.Any())
            //    {
            //        var employees = new List<Employee>
            //    {

            //        new Employee { FirstName = "Mona", LastName = "Ibrahim", Salary = 9000, DepartmentId = 1, ManagerId = 1, IsManager = false },
            //        new Employee { FirstName = "Khaled", LastName = "Mahmoud", Salary = 8500, DepartmentId = 1, ManagerId = 1, IsManager = false },
            //        new Employee { FirstName = "Yasmine", LastName = "Fathi", Salary = 8800, DepartmentId = 1, ManagerId = 1, IsManager = false },
            //        new Employee { FirstName = "Mostafa", LastName = "Nabil", Salary = 8700, DepartmentId = 1, ManagerId = 1, IsManager = false },
            //        new Employee { FirstName = "Huda", LastName = "Said", Salary = 8200, DepartmentId = 2, ManagerId = 2, IsManager = false },
            //        new Employee { FirstName = "Mahmoud", LastName = "Tarek", Salary = 8100, DepartmentId = 2, ManagerId = 2, IsManager = false },
            //        new Employee { FirstName = "Aya", LastName = "Gamal", Salary = 8300, DepartmentId = 2, ManagerId = 2, IsManager = false },
            //        new Employee { FirstName = "Fady", LastName = "Samir", Salary = 8000, DepartmentId = 2, ManagerId = 2, IsManager = false },
            //        new Employee { FirstName = "Nora", LastName = "Adel", Salary = 8900, DepartmentId = 3, ManagerId = 3, IsManager = false },
            //        new Employee { FirstName = "Tamer", LastName = "Youssef", Salary = 8600, DepartmentId = 3, ManagerId = 3, IsManager = false },
            //        new Employee { FirstName = "Rania", LastName = "Hesham", Salary = 8700, DepartmentId = 3, ManagerId = 3, IsManager = false },
            //        new Employee { FirstName = "Walid", LastName = "Hany", Salary = 8400, DepartmentId = 3, ManagerId = 3, IsManager = false }
            //    };


            //        var departments = new List<Department>()
            //        {
            //            new Department { DepartmentName = "Frontend" },
            //            new Department { DepartmentName = "Backend" },
            //            new Department { DepartmentName = "Ai" },
            //            new Department { DepartmentName = "Datascince" },
            //            new Department { DepartmentName = "HR" },
            //            new Department {DepartmentName = "IT Support" }
            //        };













            //        var tasks = new List<AssignTask>()
            //    {
            //        // Manager 1 -> employees 4,5,6,7
            //        new AssignTask { Title = "Setup Server",Description = "Install and configure Windows Server and required roles",                              Status = "In Progress", EmployeeId = 4 },
            //        new AssignTask { Title = "Develop API",      Description = "Design and implement REST API endpoints for user management and auth",                    Status = "Pending",     EmployeeId = 5 },
            //        new AssignTask { Title = "UI Revamp",        Description = "Redesign dashboard UI with responsive Bootstrap and accessibility improvements",         Status = "In Progress", EmployeeId = 6 },
            //        new AssignTask { Title = "Security Audit",   Description = "Perform security audit and remediate reported vulnerabilities across the app",           Status = "Pending",     EmployeeId = 7 },
            //        new AssignTask { Title = "Data Migration",   Description = "Migrate legacy data to the new schema while ensuring data integrity and validation",     Status = "Completed",   EmployeeId = 4 },
            //        new AssignTask { Title = "Optimize Queries", Description = "Optimize slow SQL queries and add indexes to improve database performance",              Status = "In Progress", EmployeeId = 5 },
            //        new AssignTask { Title = "Write Tests",      Description = "Create unit and integration tests covering the main business workflows and edge cases",   Status = "Pending",     EmployeeId = 6 },
            //        new AssignTask { Title = "Deploy Release",   Description = "Deploy the latest release to staging and perform post-deploy verification",             Status = "Completed",   EmployeeId = 7},
            //        new AssignTask { Title = "Customer Issue",   Description = "Investigate critical customer issue, reproduce and provide resolution steps and fix",     Status = "In Progress", EmployeeId = 4},
            //        new AssignTask { Title = "Document API",     Description = "Write comprehensive API documentation with examples for external clients",               Status = "Pending",     EmployeeId = 5},

            //        // Manager 2 -> employees 8,9,10,11
            //        new AssignTask {Title = "Recruit Candidates", Description = "Coordinate interviews, evaluate candidates and prepare shortlist for hiring",        Status = "In Progress", EmployeeId = 8 },
            //        new AssignTask { Title = "Training Plan",     Description = "Prepare training materials and schedule workshops for the development team",           Status = "Pending",     EmployeeId = 9},
            //        new AssignTask { Title = "Integrate Payment", Description = "Integrate payment gateway with secure transaction handling and test flows",           Status = "Completed",   EmployeeId = 10},
            //        new AssignTask { Title = "UI Testing",       Description = "Perform end-to-end UI testing across browsers and mobile devices and log results",     Status = "In Progress", EmployeeId = 11 },
            //        new AssignTask { Title = "Optimize Images",  Description = "Compress and optimize images assets to improve page load performance and UX",         Status = "Pending",     EmployeeId = 8},
            //        new AssignTask { Title = "Implement Cache",  Description = "Implement caching layer and invalidate cache properly to reduce DB load",             Status = "Completed",   EmployeeId = 9},
            //        new AssignTask { Title = "Client Demo",      Description = "Prepare client demo environment and create presentation materials for the meeting",    Status = "In Progress", EmployeeId = 10 },
            //        new AssignTask { Title = "Analytics Setup",  Description = "Set up analytics tracking and create KPI dashboard for monthly reports",               Status = "Pending",     EmployeeId = 11 },
            //        new AssignTask { Title = "Bug Triage",       Description = "Triage reported bugs, assign priorities and prepare fixes for high-impact issues",     Status = "Completed",   EmployeeId = 8 },
            //        new AssignTask { Title = "Refactor Code",    Description = "Refactor legacy modules to improve readability, tests and maintainability",            Status = "In Progress", EmployeeId = 9  },

            //        // Manager 3 -> employees 12,13,14,15
            //        new AssignTask { Title = "Onboard Staff",     Description = "Complete onboarding checklist and setup accounts for new staff members",              Status = "Completed",   EmployeeId = 12 },
            //        new AssignTask { Title = "Policy Update",     Description = "Review and update company policies to comply with new regulations and guidance",       Status = "In Progress", EmployeeId = 13 },
            //        new AssignTask { Title = "Payroll Run",       Description = "Prepare and validate payroll data for monthly salary disbursement and reports",        Status = "Pending",     EmployeeId = 14 },
            //        new AssignTask { Title = "Employee Survey",   Description = "Design and conduct employee satisfaction survey and analyze collected responses",     Status = "Completed",   EmployeeId = 15 },
            //        new AssignTask { Title = "Plan Workshop",     Description = "Organize soft-skills workshop and prepare agenda and training materials",               Status = "In Progress", EmployeeId = 12 },
            //        new AssignTask { Title = "Health Check",      Description = "Coordinate annual medical checkups and manage appointment scheduling",                Status = "Pending",     EmployeeId = 13 },
            //        new AssignTask { Title = "Office Move",       Description = "Plan office relocation, coordinate logistics and communicate schedule to teams",      Status = "Completed",   EmployeeId = 14 },
            //        new AssignTask { Title = "Performance Eval",  Description = "Collect performance metrics and finalize evaluation reports for Q2",                  Status = "In Progress", EmployeeId = 15 },
            //        new AssignTask { Title = "Team Event",        Description = "Plan team building event including venue, agenda and activity coordination",          Status = "Pending",     EmployeeId = 12 },
            //        new AssignTask { Title = "Resource Plan",     Description = "Allocate resources and assign staffing for upcoming projects with timelines",         Status = "Completed",   EmployeeId = 13 }
            //    };




            //        // Add Employees first (without UserId)
            //        await context.Departments.AddRangeAsync(departments);
            //        await context.SaveChangesAsync();

            //        await context.Employees.AddRangeAsync(managers);
            //        await context.SaveChangesAsync();


            //        await context.Employees.AddRangeAsync(employees);
            //        await context.SaveChangesAsync();


            //        await context.AssignTasks.AddRangeAsync(tasks);
            //        await context.SaveChangesAsync();

            //        // For each employee create a User and set UserId on employee
            //        foreach (var emp in employees)
            //        {
            //            // construct email: FirstName+LastName@Role.com
            //            var role = emp.IsManager ? "Manager" : "Employee";
            //            var localPart = $"{emp.FirstName}{emp.LastName}";
            //            var email = $"{localPart}@{role}.com";

            //            // normalize to lower to avoid duplicates due to case
            //            var normalizedEmail = email.ToLowerInvariant();

            //            var existingUser = await userManager.FindByEmailAsync(normalizedEmail);
            //            if (existingUser == null)
            //            {
            //                var password = emp.IsManager ? "Manager@12345" : "Employee@12345";
            //                var user = new User
            //                {
            //                    UserName = normalizedEmail,
            //                    Email = normalizedEmail,
            //                    EmailConfirmed = true,
            //                    FirstName = emp.FirstName,
            //                    LastName = emp.LastName
            //                };

            //                var createRes = await userManager.CreateAsync(user, password);
            //                if (createRes.Succeeded)
            //                {
            //                    await userManager.AddToRoleAsync(user, role);
            //                    // set UserId on employee
            //                    emp.UserId = user.Id;
            //                }
            //                else
            //                {
            //                    // optional: log createRes.Errors
            //                }
            //            }
            //            else
            //            {
            //                // user already exists => assign role if needed and set UserId
            //                if (!await userManager.IsInRoleAsync(existingUser, role))
            //                    await userManager.AddToRoleAsync(existingUser, role);
            //                emp.UserId = existingUser.Id;
            //            }
            //        }

            //        // save the UserId values into DB
            //        await context.SaveChangesAsync();
            //    }
            //}
        }
    }
}