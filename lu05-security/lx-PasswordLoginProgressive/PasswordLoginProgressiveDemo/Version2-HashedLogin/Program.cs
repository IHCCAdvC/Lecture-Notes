// Version 2: Hashed Password Login
// Improvement: Store hashes instead of plaintext passwords.
// Problem: Same passwords still produce the same hash.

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

Console.WriteLine("=== Insecure Store Login - Hashed Version ===");
Console.Write("Email: ");
string email = Console.ReadLine() ?? "";

Console.Write("Password: ");
string password = Console.ReadLine() ?? "";

string enteredHash = Hash(password);

var user = users.FirstOrDefault(u =>
    u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
    && u.PasswordHash == enteredHash);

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

Console.WriteLine("Notice: john@test.com and tim@test.com used the same password, so their hashes match.");

static UserRecord CreateUser(string email, string password)
{
    return new UserRecord(email, Hash(password));
}

static void WriteUserFile(List<UserRecord> users)
{
    using StreamWriter writer = new("users.txt");
    writer.WriteLine("Email,PasswordHash");

    foreach (var user in users)
    {
        writer.WriteLine($"{user.Email},{user.PasswordHash}");
    }
}

static string Hash(string password)
{
    using SHA256 sha = SHA256.Create();
    return Convert.ToHexString(
        sha.ComputeHash(
            Encoding.UTF8.GetBytes(password)));
}

record UserRecord(string Email, string PasswordHash);
