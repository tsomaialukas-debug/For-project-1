using reiderproject1.Models;
using System.Security.Cryptography;
using System.Text.Json;
using Spectre.Console;

namespace reiderproject1.Services;

public class AccountService
{
    private readonly string dataFolder;
    private readonly string usersFile;

    public List<User> Users { get; private set; } = new();

    public User? CurrentUser { get; private set; }

    public bool IsAdmin { get; private set; }

    public AccountService()
    {
        dataFolder = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Data");

        usersFile = Path.Combine(dataFolder, "users.json");

        Directory.CreateDirectory(dataFolder);

        LoadUsers();
    }

    public void AdminLogin()
    {
        Console.Write("Admin email: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Admin password: ");
        string password = ReadPassword();

        if (email.Equals("admincoll", StringComparison.OrdinalIgnoreCase) &&
            password == "aiadmin")
        {
            IsAdmin = true;
            CurrentUser = null;
            Console.WriteLine("Administrator login successful!");
        }
        else
        {
            Console.WriteLine("Invalid administrator credentials!");
        }
    }

    // SAVE USERS
    private void SaveUsers()
    {
        string json = JsonSerializer.Serialize(
            Users,
            new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText(usersFile, json);
    }

    // LOAD USERS
    private void LoadUsers()
    {
        if (File.Exists(usersFile))
        {
            string json = File.ReadAllText(usersFile);

            Users = JsonSerializer.Deserialize<List<User>>(json)
                    ?? new List<User>();
        }
    }

    // PASSWORD HASHING
    private string HashPassword(string password, byte[] salt)
    {
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            100000,
            HashAlgorithmName.SHA256,
            32);

        return Convert.ToBase64String(hash);
    }

    // SIGN UP
    public void SignUp()
    {
        while (true)
        {
            Console.Clear();
            AnsiConsole.MarkupLine(
                "[yellow]Are you sure you want to create a new account?[/]");
            AnsiConsole.MarkupLine(
                "[yellow]Warning: if you already have an account, leave registration now, " +
                "or you will need to create a new account.[/]\n");

            string confirmation = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Continue with registration?")
                    .AddChoices("Yes, create a new account", "No, go back"));

            if (confirmation == "No, go back")
                return;

            Console.Clear();
            Console.WriteLine("WARNING:");
            Console.WriteLine("- Name should have a minimum of 4 characters.");
            Console.WriteLine("- Password should have a minimum of 4 characters.");
            Console.WriteLine("- Email must contain the @ symbol.\n");

            Console.Write("Full name: ");
            string fullName = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            string password = ReadPassword();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                Console.WriteLine("Error: name is required.");
                continue;
            }

            if (fullName.Trim().Length < 4)
            {
                Console.WriteLine("Error: name must contain at least 4 characters.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Error: email is required.");
                continue;
            }

            if (!email.Contains('@'))
            {
                Console.WriteLine("Error: email must contain @.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Error: password is required.");
                continue;
            }

            if (password.Length < 4)
            {
                Console.WriteLine("Error: password must contain at least 4 characters.");
                continue;
            }

            if (Users.Any(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Error: this email is already registered.");
                continue;
            }

            byte[] salt = RandomNumberGenerator.GetBytes(16);

            string hash = HashPassword(password, salt);

            User user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = hash,
                PasswordSalt = Convert.ToBase64String(salt)
            };

            Users.Add(user);
            SaveUsers();

            Console.WriteLine("\nAccount created successfully!");
            Console.WriteLine("Now please log in.\n");

            Login();
            return;
        }
    }

    // LOG IN
    public void Login()
    {
        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Password: ");
        string password = ReadPassword();

        var user = Users.FirstOrDefault(u =>
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        if (user == null)
        {
            Console.WriteLine("Account not found!");
            return;
        }

        byte[] salt = Convert.FromBase64String(user.PasswordSalt);

        string hash = HashPassword(password, salt);

        bool correct = CryptographicOperations.FixedTimeEquals(
            Convert.FromBase64String(hash),
            Convert.FromBase64String(user.PasswordHash));

        if (correct)
        {
            CurrentUser = user;

            Console.WriteLine($"Welcome back, {user.FullName}!");
        }
        else
        {
            Console.WriteLine("Incorrect password!");
        }
    }

    // HIDDEN PASSWORD INPUT
    private string ReadPassword()
    {
        string password = "";

        ConsoleKeyInfo key;

        while ((key = Console.ReadKey(true)).Key != ConsoleKey.Enter)
        {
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

    public void Logout()
    {
        SaveUsers();
        CurrentUser = null;
        IsAdmin = false;
        Console.WriteLine("Logged out successfully!");
    }
}