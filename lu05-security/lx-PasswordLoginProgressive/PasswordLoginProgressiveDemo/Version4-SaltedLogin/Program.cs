// Version 4: Salted Password Login
// Improvement: Each user gets a unique salt.
// Same password + different salt = different hash.

using System.Security.Cryptography;
using System.Text;

var users = new List<UserRecord>
{
    CreateUser("john@test.com", "password123"),
    CreateUser("sarah@test.com", "ilovecats"),
    CreateUser("admin@store.com", "admin123"),
    CreateUser("mike@test.com", "football"),
    CreateUser("tim@test.com", "password123")
};

WriteUserFile(users);

Console.WriteLine("=== Insecure Store Login - Salted Version ===");
Console.Write("Email: ");
string email = Console.ReadLine() ?? "";

Console.Write("Password: ");
string password = Console.ReadLine() ?? "";

var user = users.FirstOrDefault(u =>
    u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

if (user is null)
{
    Console.WriteLine("Login failed.");
}
else
{
    string enteredHash = Hash(password, user.Salt);

    if (enteredHash == user.PasswordHash)
    {
        Console.WriteLine($"Login successful. Welcome, {user.Email}!");
    }
    else
    {
        Console.WriteLine("Login failed.");
    }
}

Console.WriteLine();
Console.WriteLine("=== User File Contents ===");
Console.WriteLine(File.ReadAllText("users.txt"));

Console.WriteLine("Notice: john@test.com and tim@test.com used the same password, but their hashes are different.");

static UserRecord CreateUser(string email, string password)
{
    string salt = Guid.NewGuid().ToString();
    string hash = Hash(password, salt);

    return new UserRecord(email, salt, hash);
}

static void WriteUserFile(List<UserRecord> users)
{
    using StreamWriter writer = new("users.txt");
    writer.WriteLine("Email,Salt,PasswordHash");

    foreach (var user in users)
    {
        writer.WriteLine($"{user.Email},{user.Salt},{user.PasswordHash}");
    }
}

static string Hash(string password, string salt)
{
    using SHA256 sha = SHA256.Create();
    return Convert.ToHexString(
        sha.ComputeHash(
            Encoding.UTF8.GetBytes(password + salt)));
}

record UserRecord(string Email, string Salt, string PasswordHash);
