using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using assingnment_17.Data;
using assingnment_17.Models;
using System;
using System.Linq;

namespace assingnment_17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Load configuration
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Get connection string
            var connectionString = config.GetConnectionString("DefaultConnection");

            // Configure DbContext
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

            // Run database operations
            using (var context = new AppDbContext(optionsBuilder.Options))
            {
                Console.WriteLine("Successfully connected to MySQL database.");
                context.Database.EnsureCreated();
                Console.WriteLine("Database checked or created.");

                // Seed sample data if tables are empty
                bool hasData = context.Students.Any() || context.Employees.Any() || context.Users.Any();

                if (!hasData)
                {
                    context.Students.Add(new Student { Name = "Pranav", Age = 20 });
                    context.Employees.Add(new Employee { Name = "Rohan", Department = "HR", Salary = 45000 });

                    // Simple User — only Email if table doesn’t have Name/Password
                    context.Users.Add(new User { Email = "admin@example.com" });

                    context.SaveChanges();
                    Console.WriteLine("Sample data inserted successfully.");
                }
                else
                {
                    Console.WriteLine("Data already exists. Skipping seed.");
                }

                // Display Students
                Console.WriteLine("\nStudents:");
                foreach (var student in context.Students)
                {
                    Console.WriteLine($" - {student.Name}, Age: {student.Age}");
                }

                // Display Employees
                Console.WriteLine("\nEmployees:");
                foreach (var emp in context.Employees)
                {
                    Console.WriteLine($" - {emp.Name}, Department: {emp.Department}, Salary: {emp.Salary}");
                }

                // Display Users (only Email)
                Console.WriteLine("\nUsers:");
                foreach (var user in context.Users)
                {
                    Console.WriteLine($" - {user.Email}");
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
