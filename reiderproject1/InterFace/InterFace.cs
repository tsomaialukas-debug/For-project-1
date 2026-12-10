using reiderproject1.Models;
using reiderproject1.Services;
using Spectre.Console;

namespace reiderproject1.InterFace
{
    public class InterFace
    {
        private readonly AccountService account = new();
        private readonly ShopService shop = new();

        public void Run()
        {
            while (true)
            {
                if (account.IsAdmin)
                {
                    OpenAdminPanel();
                }
                else if (account.CurrentUser == null)
                {
                    ShowWelcomeHeading("OUR SHOP");
                    string guestChoice = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title(" ")
                            .AddChoices(CenteredChoices("Shop", "Login", "Register", "More Information", "Exit")))
                        .Trim();

                    Console.Clear();

                    switch (guestChoice)
                    {
                        case "Shop":
                            OpenShop();
                            break;
                        case "Login":
                            OpenLogin();
                            break;
                        case "Register":
                            account.SignUp();
                            break;
                        case "More Information":
                            if (ShowMoreInformation())
                            {
                                SayGoodbye();
                                return;
                            }
                            break;
                        case "Exit":
                            SayGoodbye();
                            return;
                    }
                }
                else
                {
                    ShowWelcomeHeading("OUR SHOP");
                    string userChoice = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title("[bold]Welcome back[/]")
                            .AddChoices(CenteredChoices("Shop", "Cart", "Profile", "More Information", "Log Out", "Exit")))
                        .Trim();

                    Console.Clear();

                    switch (userChoice)
                    {
                        case "Shop":
                            OpenShop();
                            break;
                        case "Cart":
                            shop.ShowCart(account.CurrentUser);
                            break;
                        case "Profile":
                            OpenProfile();
                            break;
                        case "More Information":
                            if (ShowMoreInformation())
                            {
                                SayGoodbye();
                                return;
                            }
                            break;
                        case "Log Out":
                            account.Logout();
                            break;
                        case "Exit":
                            SayGoodbye();
                            return;
                    }
                }
            }
        }

        private void OpenShop()
        {
            var categories = shop.Products
                .Select(product => product.Category)
                .Distinct()
                .ToList();

            Console.Clear();
            ShowWelcomeHeading("SHOP");
            string category = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select a category")
                    .AddChoices(CenteredChoices(categories.Append("Back"))))
                .Trim();

            Console.Clear();

            if (category == "Back")
                return;

            ShowWelcomeHeading(category);
            var products = shop.Products
                .Where(product => product.Category == category)
                .ToList();

            var productChoices = products.ToDictionary(
                product => $"{product.Name} - [green]{product.Price:F2} GEL[/]",
                product => product);

            string selectedProduct = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title($"Select a product from [yellow]{category}[/]")
                    .AddChoices(CenteredChoices(productChoices.Keys)))
                .Trim();

            Console.Clear();

            Product? product = productChoices[selectedProduct];

            if (product == null)
            {
                Console.WriteLine("Product not found!");
                return;
            }

            if (account.CurrentUser == null)
            {
                Console.WriteLine("Please log in to add products to your cart.");
                return;
            }

            shop.AddToCart(account.CurrentUser, product);
        }

        private void OpenAdminPanel()
        {
            Console.Clear();
            AnsiConsole.Write(
                new Align(
                    new FigletText("ADMIN PANEL").Color(Color.Cyan),
                    HorizontalAlignment.Center));

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Administrator options")
                    .AddChoices(CenteredChoices("View Users", "View Products", "Add Product", "Remove Product", "Log Out")))
                .Trim();

            Console.Clear();

            switch (choice)
            {
                case "View Users":
                    ShowUsers();
                    break;
                case "View Products":
                    shop.ShowAllProducts();
                    break;
                case "Add Product":
                    shop.AddProduct();
                    break;
                case "Remove Product":
                    shop.RemoveProduct();
                    break;
                case "Log Out":
                    account.Logout();
                    break;
            }

            if (account.IsAdmin)
            {
                AnsiConsole.MarkupLine("\n[grey]Press any key to return to the admin panel.[/]");
                Console.ReadKey(true);
            }
        }

        private void ShowUsers()
        {
            var table = new Table().Border(TableBorder.Rounded);
            table.AddColumn("Full name");
            table.AddColumn("Email");
            table.AddColumn("Cart items");

            foreach (var user in account.Users)
            {
                table.AddRow(
                    user.FullName,
                    user.Email,
                    user.Cart.Sum(item => item.Quantity).ToString());
            }

            if (account.Users.Count == 0)
                AnsiConsole.MarkupLine("[yellow]No registered users yet.[/]");
            else
                AnsiConsole.Write(table);
        }

        private void OpenProfile()
        {
            if (account.CurrentUser == null)
                return;

            Console.Clear();
            ShowWelcomeHeading("PROFILE");
            var profile = new Panel(
                $"Name: {account.CurrentUser.FullName}\n" +
                $"Email: {account.CurrentUser.Email}\n" +
                $"Cart items: {account.CurrentUser.Cart.Sum(item => item.Quantity)}")
                .Header("Your profile")
                .Border(BoxBorder.Rounded);
            AnsiConsole.Write(new Align(profile, HorizontalAlignment.Center));
        }

        private void OpenLogin()
        {
            string loginType = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select login type")
                    .AddChoices(CenteredChoices("Customer Login", "Admin Login", "Back")))
                .Trim();

            Console.Clear();

            switch (loginType)
            {
                case "Customer Login":
                    account.Login();
                    break;
                case "Admin Login":
                    account.AdminLogin();
                    break;
            }
        }

        private bool ShowMoreInformation()
        {
            Console.Clear();
            ShowWelcomeHeading("INFORMATION");
            var location = new Panel(
                "Country: Georgia\n" +
                "City: Tbilisi\n" +
                "Street: Rustaveli Avenue\n" +
                "Road: 12")
                .Header("Where are we?")
                .Border(BoxBorder.Rounded);
            AnsiConsole.Write(new Align(location, HorizontalAlignment.Center));
            AnsiConsole.WriteLine();

            string choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title(" ")
                    .AddChoices(CenteredChoices("Back", "Exit")))
                .Trim();

            Console.Clear();
            return choice == "Exit";
        }

        private void SayGoodbye()
        {
            Console.Clear();
            ShowWelcomeHeading("GOODBYE");
            AnsiConsole.Write(new Align(
                new Text("Bye and have a great day!"),
                HorizontalAlignment.Center));
        }

        private void ShowWelcomeHeading(string text)
        {
            AnsiConsole.Write(
                new Align(
                    new FigletText(text).Color(Color.Yellow),
                    HorizontalAlignment.Center));
        }

        private IEnumerable<string> CenteredChoices(params string[] choices)
        {
            return CenteredChoices((IEnumerable<string>)choices);
        }

        private IEnumerable<string> CenteredChoices(IEnumerable<string> choices)
        {
            var choiceList = choices.ToList();
            int longestChoice = choiceList.Max(choice => choice.Length);
            int leftPadding = Math.Max(0, (Console.WindowWidth - longestChoice) / 2);

            return choiceList.Select(choice => new string(' ', leftPadding) + choice);
        }
    }
}
