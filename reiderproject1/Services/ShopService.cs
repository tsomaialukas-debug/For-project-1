namespace reiderproject1.Services;

using reiderproject1.Models;
using Spectre.Console;

public class ShopService
{
    public List<Product> Products = new()
    {
        new Product(1, "Burger", 8.50, "Fast Food"),
        new Product(2, "Pizza", 12.00, "Fast Food"),
        new Product(3, "Hot Dog", 6.00, "Fast Food"),
        new Product(3, "Shawarma", 12.00, "Fast Food"),

        new Product(4, "White Bread", 2.00, "Bakery"),
        new Product(5, "Black Bread", 2.50, "Bakery"),
        new Product(6, "Croissant", 3.50, "Bakery"),

        new Product(6, "Water", 1.00, "Drinks"),
        new Product(7, "Juice", 3.00, "Drinks"),
        new Product(8, "Coca-Cola", 2.50, "Drinks"),

        new Product(8, "Apple", 1.50, "Fruits"),
        new Product(9, "Banana", 2.00, "Fruits"),
        new Product(9, "Carrot", 1.50, "Fruits"),

        new Product(10, "Chocolate", 4.00, "Sweets"),
        new Product(11, "Candy", 2.50, "Sweets"),
        new Product(11, "Ice cream", 2.50, "Sweets"),

        new Product(12, "Milk", 3.00, "Dairy"),
        new Product(13, "Cheese", 7.00, "Dairy"),
        new Product(13, "Yogort", 5.00, "Dairy")
    };

    public void ShowCategories()
    {
        Console.WriteLine("\n--- SHOP CATEGORIES ---");

        var categories = Products
            .Select(p => p.Category)
            .Distinct()
            .ToList();

        for (int i = 0; i < categories.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {categories[i]}");
        }
    }

    public void ShowAllProducts()
    {
        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Name");
        table.AddColumn("Category");
        table.AddColumn("Price (GEL)");

        foreach (var product in Products)
        {
            table.AddRow(
                product.Id.ToString(),
                product.Name,
                product.Category,
                product.Price.ToString("F2"));
        }

        AnsiConsole.Write(new Align(table, HorizontalAlignment.Center));
    }

    public void AddProduct()
    {
        string name = AnsiConsole.Ask<string>("Product name:");
        string category = AnsiConsole.Ask<string>("Category:");
        double price = AnsiConsole.Ask<double>("Price (GEL):");

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(category) ||
            price < 0)
        {
            AnsiConsole.MarkupLine("[red]Enter a name, category, and a non-negative price.[/]");
            return;
        }

        int nextId = Products.Count == 0 ? 1 : Products.Max(product => product.Id) + 1;
        Products.Add(new Product(nextId, name, price, category));
        AnsiConsole.Write(new Align(
            new Markup($"[green]{name} was added successfully.[/]"),
            HorizontalAlignment.Center));
    }

    public void RemoveProduct()
    {
        if (Products.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]There are no products to remove.[/]");
            return;
        }

        var productChoices = Products
            .Select(product =>
                $"{product.Name} - {product.Price:F2} GEL ({product.Category})")
            .ToList();

        string selectedProduct = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Select a product to remove")
                .AddChoices(CenteredChoices(productChoices)))
            .Trim();

        Console.Clear();

        int selectedIndex = productChoices.IndexOf(selectedProduct);
        Product product = Products[selectedIndex];
        Products.Remove(product);
        AnsiConsole.Write(new Align(
            new Markup($"[green]{product.Name} was removed successfully.[/]"),
            HorizontalAlignment.Center));
    }

    public void ShowProducts(string category)
    {
        var products = Products
            .Where(p => p.Category == category)
            .ToList();

        AnsiConsole.Write(new Align(
            new FigletText(category).Color(Color.Yellow),
            HorizontalAlignment.Center));

        foreach (var product in products)
        {
            AnsiConsole.Write(new Align(
                new Text($"{product.Id}. {product.Name} - {product.Price:F2} GEL"),
                HorizontalAlignment.Center));
        }
    }

    public void AddToCart(User user, Product product)
    {
        int quantity = int.Parse(AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"How many [yellow]{product.Name}[/] would you like?")
                .AddChoices(CenteredChoices(Enumerable.Range(1, 10).Select(number => number.ToString()))))
            .Trim());

        Console.Clear();

        var item = user.Cart.FirstOrDefault(
            c => c.Product.Id == product.Id);

        if (item != null)
            item.Quantity += quantity;
        else
            user.Cart.Add(new CartItem(product, quantity));

        AnsiConsole.Write(new Align(
            new Text($"{product.Name} x{quantity} added to your cart!"),
            HorizontalAlignment.Center));
    }

    public void ShowCart(User user)
    {
        AnsiConsole.Write(new Align(
            new FigletText("YOUR CART").Color(Color.Yellow),
            HorizontalAlignment.Center));

        if (user.Cart.Count == 0)
        {
            AnsiConsole.Write(new Align(
                new Text("Your cart is empty!"),
                HorizontalAlignment.Center));
            return;
        }

        double total = 0;

        foreach (var item in user.Cart)
        {
            double price = item.Product.Price * item.Quantity;
            total += price;

            AnsiConsole.Write(new Align(
                new Text($"{item.Product.Name} x{item.Quantity} = {price:F2} GEL"),
                HorizontalAlignment.Center));
        }

        AnsiConsole.Write(new Align(
            new Text($"TOTAL: {total:F2} GEL"),
            HorizontalAlignment.Center));

        string choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("What would you like to do?")
                .AddChoices(CenteredChoices(new[] { "Cheak out", "Back" })))
            .Trim();

        if (choice == "Cheak out")
        {
            Console.Clear();
            AnsiConsole.Write(new Align(
                new Panel("This is the prototipe, we are sorry for that we didn't finished this cite.")
                    .Header("Cheak out")
                    .Border(BoxBorder.Rounded),
                HorizontalAlignment.Center));
            AnsiConsole.MarkupLine("\n[grey]Press any key to return.[/]");
            Console.ReadKey(true);
        }
    }

    static IEnumerable<string> CenteredChoices(IEnumerable<string> choices)
    {
        var choiceList = choices.ToList();
        int longestChoice = choiceList.Max(choice => choice.Length);
        int leftPadding = Math.Max(0, (Console.WindowWidth - longestChoice) / 2);

        return choiceList.Select(choice => new string(' ', leftPadding) + choice);
    }
}