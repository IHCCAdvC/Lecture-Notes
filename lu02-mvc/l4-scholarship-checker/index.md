# Scholarship Checker

<!-- Old Repo: https://github.com/IHCCAdvC/scholarship-checker -->

## Purpose

The purpose of this example is to practice adding business logic to a scaffolded ASP.NET Core MVC application.

The scaffolded code will create basic CRUD pages, but you will modify the controller and views so the application makes a decision automatically.

---

## Create the Project

```bash
dotnet new mvc -o ScholarshipChecker
cd ScholarshipChecker
```

---

## Add Required Packages

```bash
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.SQLite
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

---

## Model Requirements

Create a model called `ScholarshipApplication`.

The model should include:

| Property              | Type   | Notes                                                  |
| --------------------- | ------ | ------------------------------------------------------ |
| Id                    | int    | Primary key                                            |
| StudentName           | string | Required                                               |
| GPA                   | double | Must be between 0.0 and 4.0                            |
| CreditsCompleted      | int    | Must be between 0 and 200                              |
| HasDisciplinaryRecord | bool   | True or false                                          |
| Decision              | string | Calculated by the application, not entered by the user |

Use appropriate DataAnnotations where needed.

---

## Scaffold Controller and Views

```bash
dotnet aspnet-codegenerator controller -name ScholarshipApplicationsController -m ScholarshipApplication -dc ScholarshipChecker.Data.ScholarshipCheckerContext --relativeFolderPath Controllers --useDefaultLayout --referenceScriptLibraries --databaseProvider sqlite
```

---

## Create the Database

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## Modify the Create View

Open:

```text
Views/ScholarshipApplications/Create.cshtml
```

Remove the `Decision` input from the form.

The user should only enter:

- Student Name
- GPA
- Credits Completed
- Has Disciplinary Record

The application should calculate the decision.

---

## Modify the Edit View

Open:

```text
Views/ScholarshipApplications/Edit.cshtml
```

Remove the `Decision` input from the form.

The decision should be recalculated by the controller after the user edits the application.

---

## Modify the Controller

Open:

```text
Controllers/ScholarshipApplicationsController.cs
```

Add business logic that determines the scholarship decision.

Example rules:

- If the student has a disciplinary record, deny the application.
- If the student has a GPA of at least 3.5 and at least 30 credits, approve the application.
- If the student has a GPA of at least 3.0 and at least 45 credits, approve the application.
- Otherwise, deny the application.

The `Decision` property should be set inside the controller before saving to the database.

---

## Modify the Create POST Action

The POST version of `Create` should:

1. Receive the submitted application.
2. Check if the model is valid.
3. Calculate the `Decision`.
4. Save the application to the database.
5. Redirect the user to the `Details` page for the application that was just created.

Do not redirect to `Index`.

### Security Requirement

Remove `Decision` from the `Bind` attribute.

The user should not be allowed to submit a decision through the HTTP request.

The controller should always calculate the value.

---

## Modify the Edit POST Action

The POST version of `Edit` should:

1. Receive the updated application.
2. Check if the model is valid.
3. Recalculate the `Decision`.
4. Save the application to the database.
5. Redirect the user to the `Details` page for the application that was just edited.

Do not redirect to `Index`.

### Security Requirement

Remove `Decision` from the `Bind` attribute.

The controller should always calculate the value rather than trusting user input.

What happens if `Decision` is not removed?

---

## Details Page

The Details page should display the final calculated decision.

The user should be able to see whether the scholarship application was approved or denied.

---

## Main Idea

The user enters information into a form.

The controller applies business rules.

The application calculates the decision.

The user sees the result on the Details page.

This example demonstrates why business logic belongs on the server and why applications should not trust values submitted by the client.
