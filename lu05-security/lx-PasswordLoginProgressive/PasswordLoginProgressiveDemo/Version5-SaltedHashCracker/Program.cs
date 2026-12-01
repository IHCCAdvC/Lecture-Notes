// Version 5: Cracking Salted Hashes
// Demo goal: Show that salt helps, but weak passwords can still be guessed.
// The attacker must hash every guess with each user's unique salt.

using System.Security.Cryptography;
using System.Text;

string[] commonPasswords =
{
    "password",
    "password123",
    "football",
    "admin123",
    "letmein",
    "ilovecats",
    "qwerty",
    "welcome",
    "store123"
};

var users = new List<UserRecord>();

AddUser("john@test.com", "password123");
AddUser("sarah@test.com", "ilovecats");
AddUser("admin@store.com", "admin123");
AddUser("mike@test.com", "football");
AddUser("tim@test.com", "password123");

WriteUserFile(users);

Console.WriteLine("=== Stolen Salted User File ===");
Console.WriteLine(File.ReadAllText("users.txt"));

Console.WriteLine("=== Simple Salted Hash Cracker ===");
Console.WriteLine("Trying common passwords using each user's salt...");
Console.WriteLine();

foreach (var user in users)
{
    bool found = false;

    foreach (string guess in commonPasswords)
    {
        string guessHash = Hash(guess, user.Salt);

        if (guessHash == user.PasswordHash)
        {
            Console.WriteLine($"{user.Email} password found: {guess}");
            found = true;
            break;
        }
    }

    if (!found)
    {
        Console.WriteLine($"{user.Email} password not found.");
    }
}

Console.WriteLine();
Console.WriteLine("Lesson:");
Console.WriteLine("Salt prevents identical passwords from having identical hashes.");
Console.WriteLine("Salt also prevents one precomputed table from working against every user.");
Console.WriteLine("But weak passwords can still be guessed.");
Console.WriteLine("Real systems use slow password hashing algorithms such as PBKDF2, bcrypt, scrypt, or Argon2.");

void AddUser(string email, string password)
{
    string salt = Guid.NewGuid().ToString();
    string hash = Hash(password, salt);

    users.Add(new UserRecord(email, salt, hash));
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
