using System;
using System.Collections.Generic;
using System.Text;

using AgentAAS.Users;
using AgentAAS.Services;
using AgentAAS.Repositories;
using MongoDB.Driver;
using AgentAAS.Factories;
using AgentAAS.Core;
using AgentAAS.Documents;

namespace AgentAAS.UI
{
    public class ConsoleUI
    {
        private readonly AuthenticationService auth;
        private readonly BusinessRepository businessRepo;
        private readonly ComponentCatalog catalog;
        private readonly RagPipelineFactory pipelineFactory;
        private readonly ComponentSettingsRepository componentSettingsRepo;

        public ConsoleUI(
            AuthenticationService auth,
            BusinessRepository businessRepo,
            ComponentCatalog catalog,
            RagPipelineFactory pipelineFactory,
            ComponentSettingsRepository componentSettingsRepo)
        {
            this.auth = auth;
            this.businessRepo = businessRepo;
            this.catalog = catalog;
            this.pipelineFactory = pipelineFactory;
            this.componentSettingsRepo = componentSettingsRepo;
        }

        public async Task RunAsync()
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
                        await LoginAsync();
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

        private async Task LoginAsync()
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
                        await BusinessDashboardAsync(admin);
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
                        ManageComponentCatalog();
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
        private void ManageComponentCatalog()
        {
            while (true)
            {
                Console.Clear();
                PrintHeader("COMPONENT CATALOG");

                var components = catalog.GetAll();

                for (int i = 0; i < components.Count; i++)
                {
                    var c = components[i];

                    string status = c.IsEnabled
                        ? "Enabled"
                        : "Disabled";

                    Console.WriteLine(
                        $"{i + 1}. {c.DisplayName} | " +
                        $"{c.Kind} | " +
                        $"${c.PricePerMonth:F2}/month | " +
                        $"{status}"
                    );
                }

                Console.WriteLine("\n0. Return");

                if (!int.TryParse(
                    Read("Select component to manage"),
                    out int choice))
                {
                    Console.WriteLine("Invalid selection.");
                    Pause();
                    continue;
                }

                if (choice == 0)
                    return;

                if (choice < 1 || choice > components.Count)
                {
                    Console.WriteLine("Invalid selection.");
                    Pause();
                    continue;
                }

                EditComponent(components[choice - 1]);
            }
        }
        private void EditComponent(ComponentInfo component)
        {
            Console.Clear();
            PrintHeader("EDIT COMPONENT");

            Console.WriteLine($"Name: {component.DisplayName}");
            Console.WriteLine($"Kind: {component.Kind}");
            Console.WriteLine($"Current price: ${component.PricePerMonth:F2}");
            Console.WriteLine($"Enabled: {component.IsEnabled}");

            decimal price = component.PricePerMonth;
            bool enabled = component.IsEnabled;

            Console.WriteLine("\n1. Change price");
            Console.WriteLine("2. Toggle availability");
            Console.WriteLine("0. Cancel");

            switch (Read("Select an option"))
            {
                case "1":
                    if (!decimal.TryParse(
                        Read("Enter new monthly price"),
                        out price) || price < 0)
                    {
                        Console.WriteLine("Invalid price.");
                        Pause();
                        return;
                    }

                    break;

                case "2":
                    if (enabled &&
                        catalog.GetOptions(component.Kind).Count <= 1)
                    {
                        Console.WriteLine(
                            "Cannot disable the last available " +
                            "component in this category.");

                        Pause();
                        return;
                    }

                    enabled = !enabled;
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    Pause();
                    return;
            }

            try
            {
                componentSettingsRepo.Save(
                    new ComponentSettingsDocument
                    {
                        ComponentId = component.ComponentId,
                        PricePerMonth = price,
                        IsEnabled = enabled
                    }
                );

                component.SetPrice(price);
                component.SetAvailability(enabled);

                Console.WriteLine("Component updated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Update failed: {ex.Message}");
            }

            Pause();
        }

        private async Task BusinessDashboardAsync(BusinessAdmin admin)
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
                        ConfigureAgent(admin);
                        break;

                    case "2":
                        ViewConfiguration(admin);
                        break;

                    case "3":
                        await UploadDocumentAsync(admin);
                        break;
                    case "4":
                        await AskQuestionAsync(admin);
                        break;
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
        private string SelectComponent(ComponentKind kind)
        {
            var options = catalog.GetOptions(kind);

            if (options.Count == 0)
                throw new InvalidOperationException(
                    $"No components available for {kind}"
                );

            Console.WriteLine($"\nSelect {kind}:");

            for (int i = 0; i < options.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {options[i].DisplayName}" +
                    $" (${options[i].PricePerMonth:F2}/month)"
                );
            }

            while (true)
            {
                string input = Read("Select an option");

                if (int.TryParse(input, out int choice) &&
                    choice >= 1 &&
                    choice <= options.Count)
                {
                    return options[choice - 1].ComponentId;
                }

                Console.WriteLine("Invalid selection.");
            }
        }
        private void ConfigureAgent(BusinessAdmin admin)
        {
            Console.Clear();
            PrintHeader("CONFIGURE AGENT");

            var config = new RagConfiguration
            {
                LlmChoice = SelectComponent(
                    ComponentKind.LanguageModel),

                EmbeddingChoice = SelectComponent(
                    ComponentKind.EmbeddingModel),

                VectorStoreChoice = SelectComponent(
                    ComponentKind.VectorStore),

                AgentChoice = SelectComponent(
                    ComponentKind.Agent)
            };

            config.SystemPrompt = Read("Enter system prompt");

            while (true)
            {
                if (int.TryParse(Read("Enter Top K"), out int k)
                    && k > 0)
                {
                    config.TopK = k;
                    break;
                }

                Console.WriteLine("Enter a positive integer.");
            }

            decimal totalPrice =
                catalog.GetPrice(config.LlmChoice) +
                catalog.GetPrice(config.EmbeddingChoice) +
                catalog.GetPrice(config.VectorStoreChoice) +
                catalog.GetPrice(config.AgentChoice);

            Console.WriteLine(
                $"\nMonthly price: ${totalPrice:F2}"
            );

            if (Read("Confirm configuration (y/n)") != "y")
                return;

            var updatedBusiness = new AgentAAS.Entities.Business(
                admin.Business.Id,
                admin.Business.Name,
                config
            );

            if (businessRepo.UpdateConfiguration(updatedBusiness))
            {
                admin.Business.Configure(config);
                Console.WriteLine("Configuration saved!");
            }
            else
            {
                Console.WriteLine("Failed to save configuration.");
            }

            Pause();
        }
        private void ViewConfiguration(BusinessAdmin admin)
        {
            Console.Clear();
            PrintHeader("AGENT CONFIGURATION");

            var config = admin.Business.Configuration;

            if (config == null)
            {
                Console.WriteLine("Agent has not been configured.");
                Pause();
                return;
            }

            string[] selectedComponents =
            {
                config.LlmChoice,
                config.EmbeddingChoice,
                config.VectorStoreChoice,
                config.AgentChoice
            };

            decimal totalPrice = 0m;

            foreach (string id in selectedComponents)
            {
                var component = catalog.GetById(id);

                Console.WriteLine(
                    $"{component.Kind}: {component.DisplayName}" +
                    $" (${component.PricePerMonth:F2}/month)"
                );

                totalPrice += component.PricePerMonth;
            }

            Console.WriteLine($"\nTop K: {config.TopK}");
            Console.WriteLine($"System Prompt: {config.SystemPrompt}");
            Console.WriteLine($"Monthly Price: ${totalPrice:F2}");

            Pause();
        }
        private async Task UploadDocumentAsync(BusinessAdmin admin)
        {
            Console.Clear();
            PrintHeader("UPLOAD DOCUMENT");

            if (admin.Business.Configuration == null)
            {
                Console.WriteLine("Configure your agent first.");
                Pause();
                return;
            }

            string filePath = Read("Enter document path")
                .Trim()
                .Trim('"');

            try
            {
                var pipeline = await pipelineFactory.CreateAsync(admin.Business);

                Console.WriteLine("Processing document...");

                await pipeline.UploadDocumentAsync(filePath);

                Console.WriteLine(
                    "Document uploaded successfully!"
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Upload failed: {ex.Message}");
            }

            Pause();
        }
        private async Task AskQuestionAsync(BusinessAdmin admin)
        {
            Console.Clear();
            PrintHeader("CHAT WITH YOUR AGENT");

            if (admin.Business.Configuration == null)
            {
                Console.WriteLine("Configure your agent first.");
                Pause();
                return;
            }

            try
            {
                var pipeline = await pipelineFactory
                    .CreateAsync(admin.Business);

                Console.WriteLine("Type 'exit' to return.\n");

                while (true)
                {
                    string question = Read("You");

                    if (question.Equals(
                        "exit",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }

                    if (string.IsNullOrWhiteSpace(question))
                        continue;

                    try
                    {
                        string answer = await pipeline
                            .AskQuestionAsync(question);

                        Console.WriteLine($"\nAgent: {answer}\n");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Agent error: {ex.Message}");
                Pause();
            }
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
