using System;
using System.Collections.Generic;
using System.Text;

using AgentAAS.Users;
using AgentAAS.Services;
using AgentAAS.Repositories;
using MongoDB.Driver;

namespace AgentAAS.UI
{
    public class ConsoleUI
    {
        private readonly AuthenticationService auth;
        private readonly BusinessRepository businessRepo;

        public ConsoleUI(
            AuthenticationService auth,
            BusinessRepository businessRepo)
        {
            this.auth = auth;
            this.businessRepo = businessRepo;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();

                PrintHeader("AGENT AS A SERVICE");

                bool hasAdmin = auth.HasPlatformAdmin();

                Console.WriteLine("1. Login");
                Console.WriteLine("2. Business Admin Signup");

                if (!hasAdmin)
                    Console.WriteLine("3. Platform Admin Setup");

                Console.WriteLine("0. Exit");

                switch (Read("Select an option"))
                {
                    case "1":
                        Login();
                        break;

                    case "2":
                        BusinessSignup();
                        break;

                    case "3" when !hasAdmin:
                        PlatformSignup();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        Pause();
                        break;
                }
            }
        }

        private void Login()
        {
            Console.Clear();
            PrintHeader("LOGIN");

            string username = Read("Username");
            string password = ReadPassword("Password");

            try
            {
                User? user = auth.Login(username, password);

                if (user == null)
                {
                    Console.WriteLine("Invalid credentials.");
                    Pause();
                    return;
                }

                switch (user)
                {
                    case PlatformAdmin admin:
                        PlatformDashboard(admin);
                        break;

                    case BusinessAdmin admin:
                        BusinessDashboard(admin);
                        break;
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                Pause();
            }
            catch (MongoException)
            {
                Console.WriteLine("Database operation failed.");
                Pause();
            }
        }

        private void PlatformSignup(
            PlatformAdmin? currentAdmin = null)
        {
            Console.Clear();
            PrintHeader("PLATFORM ADMIN SIGNUP");

            string username = Read("Username");
            string password = ReadPassword("Password");
            string confirm = ReadPassword("Confirm password");

            if (password != confirm)
            {
                Console.WriteLine("Passwords do not match.");
                Pause();
                return;
            }

            try
            {
                auth.RegisterPlatformAdmin(
                    username,
                    password,
                    currentAdmin
                );

                Console.WriteLine(
                    "Platform admin created successfully!"
                );
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (MongoException)
            {
                Console.WriteLine("Database operation failed.");
            }

            Pause();
        }

        private void BusinessSignup()
        {
            Console.Clear();
            PrintHeader("BUSINESS ADMIN SIGNUP");

            string businessName = Read("Business name");
            string username = Read("Username");
            string password = ReadPassword("Password");
            string confirm = ReadPassword("Confirm password");

            if (password != confirm)
            {
                Console.WriteLine("Passwords do not match.");
                Pause();
                return;
            }

            try
            {
                BusinessAdmin admin = auth.RegisterBusinessAdmin(
                    username,
                    password,
                    businessName
                );

                Console.WriteLine("Account created successfully!");
                Console.WriteLine($"Business ID: {admin.Business.Id}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (MongoException)
            {
                Console.WriteLine("Database operation failed.");
            }

            Pause();
        }

        private void PlatformDashboard(PlatformAdmin admin)
        {
            while (true)
            {
                Console.Clear();
                PrintHeader("PLATFORM ADMIN DASHBOARD");

                Console.WriteLine($"Welcome, {admin.Username}\n");

                Console.WriteLine("1. Create business");
                Console.WriteLine("2. List businesses");
                Console.WriteLine("3. Create platform admin");
                Console.WriteLine("4. Manage component catalog");
                Console.WriteLine("0. Logout");

                switch (Read("Select an option"))
                {
                    case "1":
                        BusinessSignup();
                        break;

                    case "2":
                        ListBusinesses();
                        break;

                    case "3":
                        PlatformSignup(admin);
                        break;

                    case "4":
                        NotImplemented();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        Pause();
                        break;
                }
            }
        }

        private void BusinessDashboard(BusinessAdmin admin)
        {
            while (true)
            {
                Console.Clear();
                PrintHeader("BUSINESS ADMIN DASHBOARD");

                Console.WriteLine($"Welcome, {admin.Username}");
                Console.WriteLine($"Business: {admin.Business.Name}");
                Console.WriteLine($"Business ID: {admin.Business.Id}\n");

                Console.WriteLine("1. Configure agent");
                Console.WriteLine("2. View configuration");
                Console.WriteLine("3. Upload document");
                Console.WriteLine("4. Ask question");
                Console.WriteLine("5. Manage API keys");
                Console.WriteLine("0. Logout");

                switch (Read("Select an option"))
                {
                    case "1":
                    case "2":
                    case "3":
                    case "4":
                    case "5":
                        NotImplemented();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        Pause();
                        break;
                }
            }
        }

        private void ListBusinesses()
        {
            Console.Clear();
            PrintHeader("REGISTERED BUSINESSES");

            var businesses = businessRepo.GetAll();

            if (businesses.Count == 0)
            {
                Console.WriteLine("No businesses registered.");
            }

            foreach (var business in businesses)
            {
                Console.WriteLine(
                    $"ID: {business.Id} | Name: {business.Name}"
                );
            }

            Pause();
        }

        private static void PrintHeader(string title)
        {
            Console.WriteLine(new string('=', 45));
            Console.WriteLine(title);
            Console.WriteLine(new string('=', 45));
            Console.WriteLine();
        }

        private static string Read(string message)
        {
            Console.Write($"{message}: ");
            return Console.ReadLine() ?? "";
        }

        private static string ReadPassword(string message)
        {
            Console.Write($"{message}: ");

            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                    break;

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password[..^1];
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }

            Console.WriteLine();

            return password;
        }

        private static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }

        private static void NotImplemented()
        {
            Console.WriteLine("\nComing soon.");
            Pause();
        }
    }
}
