// Version 3: Cracking Unsalted Hashes
// Demo goal: Show that hashes are not decrypted.
// The attacker guesses passwords, hashes each guess, and compares the result.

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

var users = new List<UserRecord>
{
    new("john@test.com", Hash("password123")),
    new("sarah@test.com", Hash("ilovecats")),
    new("admin@store.com", Hash("admin123")),
    new("mike@test.com", Hash("football")),
    new("tim@test.com", Hash("password123"))
};

WriteUserFile(users);

Console.WriteLine("=== Stolen User File ===");
Console.WriteLine(File.ReadAllText("users.txt"));

Console.WriteLine("=== Simple Hash Cracker ===");
Console.WriteLine("Trying common passwords...");
Console.WriteLine();

foreach (var user in users)
{
    bool found = false;

    foreach (string guess in commonPasswords)
    {
        string guessHash = Hash(guess);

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
Console.WriteLine("Lesson: The attacker did not decrypt anything. They guessed, hashed, and compared.");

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
