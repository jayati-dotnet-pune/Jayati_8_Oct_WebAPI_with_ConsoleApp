using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace EmployeeClientApp
{
    public class Employee
    {
        public int Id { get; set; }  // Optional for POST if auto-generated
        public string Name { get; set; }
        public string Department { get; set; }
        public long Mobile { get; set; }
        public string Email { get; set; }
    }

    class Program
    {
        private static readonly HttpClient client = new HttpClient();

        static async Task Main(string[] args)
        {
            client.BaseAddress = new Uri("http://localhost:5021/");

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n====== Employee Management ======");
                Console.WriteLine("1. Add New Employee");
                Console.WriteLine("2. Delete Employee by ID");
                Console.WriteLine("3. Get All Employees");
                Console.WriteLine("4. Get Employee by ID");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option (1-5): ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await AddEmployeeFromInput();
                        break;
                    case "2":
                        await DeleteEmployee();
                        break;
                    case "3":
                        await GetAllEmployees();
                        break;
                    case "4":
                        await GetEmployeeById();
                        break;
                    case "5":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }

            Console.WriteLine("Goodbye!");
        }

        private static async Task AddEmployeeFromInput()
        {
            Console.Write("Enter name: ");
            var name = Console.ReadLine();
            Console.Write("Enter department: ");
            var dept = Console.ReadLine();
            Console.Write("Enter mobile: ");
            var mobileInput = Console.ReadLine();
            Console.Write("Enter email: ");
            var email = Console.ReadLine();

            if (!long.TryParse(mobileInput, out long mobile))
            {
                Console.WriteLine("Invalid mobile number.");
                return;
            }

            var employee = new EmployeeClientApp.Employee
            {
                Name = name,
                Department = dept,
                Mobile = mobile,
                Email = email
            };

            var json = JsonConvert.SerializeObject(employee);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/employee", content);
            Console.WriteLine(response.IsSuccessStatusCode
                ? "Employee added successfully."
                : $"Failed to add employee. Status code: {response.StatusCode}");
        }

        private static async Task GetAllEmployees()
        {
            var response = await client.GetAsync("api/employee");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var employees = JsonConvert.DeserializeObject<List<Employee>>(json);

                Console.WriteLine("\n--- All Employees ---");
                foreach (var emp in employees)
                {
                    Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Dept: {emp.Department}, Mobile: {emp.Mobile}, Email: {emp.Email}");
                }
            }
            else
            {
                Console.WriteLine("Failed to fetch employees.");
            }
        }

        private static async Task GetEmployeeById()
        {
            Console.Write("Enter Employee ID: ");
            var input = Console.ReadLine();
            if (!int.TryParse(input, out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var response = await client.GetAsync($"api/employee/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var emp = JsonConvert.DeserializeObject<Employee>(json);
                Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Dept: {emp.Department}, Mobile: {emp.Mobile}, Email: {emp.Email}");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
        }

        private static async Task DeleteEmployee()
        {
            Console.Write("Enter Employee ID to delete: ");
            var input = Console.ReadLine();
            if (!int.TryParse(input, out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var response = await client.DeleteAsync($"api/employee/{id}");
            Console.WriteLine(response.IsSuccessStatusCode
                ? "Employee deleted successfully."
                : $"Failed to delete employee. Status: {response.StatusCode}");
        }
    }
}
