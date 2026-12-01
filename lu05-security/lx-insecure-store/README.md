# Insecure Store

<!-- https://github.com/IHCCAdvC/InsecureStore/tree/main -->

This is an intentionally vulnerable ASP.NET Core MVC application for classroom security demonstrations.

## Purpose

The goal is to show students a security issue, exploit it, explain why it happened, and then fix it together.

## Important

Do not deploy this application. It intentionally contains security problems.

## Demo Accounts

Admin:
- Email: admin@test.com
- Password: Password123!

Customer:
- Email: customer@test.com
- Password: Password123!

## How to Run

```bash
dotnet restore
dotnet run
```

The app uses SQLite and creates/seeds `insecurestore.db` automatically on startup.

## Built-In Security Issues

- Plain-text passwords
- SQL injection in login
- XSS in product reviews
- Overposting in product edit
- Broken authorization for admin page
- Broken object-level authorization in orders
- Missing anti-forgery protections on some actions

## SQL Injection Demo

Go to `/Account/Login` and try:

Email:

```text
' OR 1=1 --
```

Password:

```text
anything
```

## XSS Demo

Go to a product details page and submit a review comment:

```html
<script>alert("XSS Demo")</script>
```

## Overposting Demo

Go to a product edit page. The form only shows Name, Description, and Price.

Use browser DevTools or an HTTP client to submit extra fields such as:

```text
IsFeatured=true
IsAdminOnly=true
InternalCost=0.01
Discontinued=false
```

The current controller accepts the entire `Product` model and saves it.

## Broken Authorization Demo

Go directly to:

```text
/Admin
```

The page is supposed to be admin-only, but it currently has no authorization.
