// Version 1: Plaintext Password Login
// Problem: Passwords are stored exactly as users typed them.
// Demo goal: Show that sign-in works, but the "database" exposes passwords immediately.

var users = new List<UserRecord>
{
    new("john@test.com", "password123"),
    new("sarah@test.com", "ilovecats"),
    new("admin@store.com", "admin123"),
    new("mike@test.com", "football")
};

WriteUserFile(users);

Console.WriteLine("=== Insecure Store Login ===");
Console.Write("Email: ");
string email = Console.ReadLine() ?? "";

Console.Write("Password: ");
string password = Console.ReadLine() ?? "";

var user = users.FirstOrDefault(u =>
    u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
    && u.Password == password);

if (user is null)
{
    Console.WriteLine("Login failed.");
}
else
{
    Console.WriteLine($"Login successful. Welcome, {user.Email}!");
}

Console.WriteLine();
Console.WriteLine("=== User File Contents ===");
Console.WriteLine(File.ReadAllText("users.txt"));

static void WriteUserFile(List<UserRecord> users)
{
    using StreamWriter writer = new("users.txt");
    writer.WriteLine("Email,Password");

    foreach (var user in users)
    {
        writer.WriteLine($"{user.Email},{user.Password}");
    }
}

record UserRecord(string Email, string Password);
