# Password Login Progressive Demo

<!-- Download from Blackboard as "Password Login Demo" -->

This version is designed for a classroom lecture where each step feels like the same tiny login system getting improved.

Each folder is its own console app.

To run one:

```bash
cd Version1-PlaintextLogin
dotnet run
```

## Suggested demo order

### Version 1 - Plaintext Login

Run the program and sign in with:

```text
john@test.com
password123
```

Then show `users.txt`.

Teaching point: If someone steals the file, they immediately know every password.

### Version 2 - Hashed Login

Run the program and sign in with the same credentials.

Show `users.txt`.

Teaching point: Passwords are no longer readable, but users with the same password have the same hash.

### Version 3 - Hash Cracker

Run the cracker.

Teaching point: The attacker does not decrypt the password. They guess common passwords, hash each guess, and compare.

### Version 4 - Salted Login

Run the program and sign in again.

Show `users.txt`.

Teaching point: Same password + different salt = different hash.

### Version 5 - Salted Hash Cracker

Run the cracker.

Teaching point: Salt helps, but weak passwords can still be guessed. Real applications use slow password hashing algorithms like PBKDF2, bcrypt, scrypt, or Argon2.

## Important note

These demos use SHA-256 because it is easy for students to read. Do not use simple SHA-256 password hashing in a real production application.
