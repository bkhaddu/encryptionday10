using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class User
{
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; }

    public User(string username, string passwordHash, string role)
    {
        Username = username;
        PasswordHash = passwordHash;
        Role = role;
    }
}

class Program
{
    static List<User> users = new List<User>();
    static string logFile = "log.txt";

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== Secure Login System =====");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Exit");
            Console.Write("Enter choice: ");

            try
            {
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        RegisterUser();
                        break;
                    case 2:
                        LoginUser();
                        break;
                    case 3:
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: Invalid input.");
                Log("Error: " + ex.Message);
            }
        }
    }

    static void RegisterUser()
    {
        Console.Write("\nEnter username: ");
        string username = Console.ReadLine();

        Console.Write("Enter password: ");
        string password = Console.ReadLine();

        Console.Write("Enter role (Admin/User): ");
        string role = Console.ReadLine();

        foreach (User user in users)
        {
            if (user.Username == username)
            {
                Console.WriteLine("Username already exists!");
                return;
            }
        }

        string hashedPassword = HashPassword(password);

        users.Add(new User(username, hashedPassword, role));

        Console.WriteLine("User registered successfully!");
        Log($"User registered: {username}, Role: {role}");
    }

    static void LoginUser()
    {
        Console.Write("\nEnter username: ");
        string username = Console.ReadLine();

        Console.Write("Enter password: ");
        string password = Console.ReadLine();

        string hashedPassword = HashPassword(password);

        foreach (User user in users)
        {
            if (user.Username == username && user.PasswordHash == hashedPassword)
            {
                Console.WriteLine("Login successful!");
                Console.WriteLine($"Welcome {user.Username}");
                Console.WriteLine($"Role: {user.Role}");

                Log($"Login successful: {username}");

                RoleBasedAccess(user.Role);
                return;
            }
        }

        Console.WriteLine("Invalid username or password!");
        Log($"Failed login attempt for username: {username}");
    }

    static void RoleBasedAccess(string role)
    {
        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\nAdmin Access Granted");
            Console.WriteLine("You can manage users and view reports.");
        }
        else if (role.Equals("User", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\nUser Access Granted");
            Console.WriteLine("You can view your profile.");
        }
        else
        {
            Console.WriteLine("\nLimited Access");
        }
    }

    static string HashPassword(string password)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

            StringBuilder builder = new StringBuilder();

            foreach (byte b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }

            return builder.ToString();
        }
    }

    static void Log(string message)
    {
        string logMessage = $"{DateTime.Now} - {message}";
        File.AppendAllText(logFile, logMessage + Environment.NewLine);
    }
}