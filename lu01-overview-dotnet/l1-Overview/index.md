---
title: L1 - ASP.NET Overview
---

# APS.NET Overview

ASP.NET is a UI framework focused towards combining functionalities of coding languages like C# to build interactivity between back-end and front-end HTML code.

- What does ASP mean and what is the purpose of it?
    - ASP stands for Active Server Pages
- What are the differences between ASP.NET and ASP.NET Core?
    - There are numerous differences, we’ll only focus on a few.
        - ASP.NET Core allows us to use Razor Pages instead of taking a MVC approach.
        - ASP.NET Core is cross-platform opposed to ASP.NET
        - ASP.NET Core put a heavy emphasis on performance over ASP.NET
- Explain what they do and a difference between the frameworks below
    - Model-View-Controller (MVC)
        - Renders UI
        - User requests are routed to a controller, controller handles user actions and/or retrieves results. The controller chooses the view to display to the user and provides the model with any data required.
    - Razor Pages
        - Razor pages is a page-based model for building server rendered web UI.
        - Dynamically rendered on the server using the provided HTML and CSS.
        - Built on ASP.NET Core MVC
        - Allows us to quickly update UI
        - Groups of related pages can be kept in their own namespace and directory
        - View specific logic and view models can be kept together in their own namespace and directory
        - Easily integrate C# code to run alongside you HTML.
- What is the purpose of Entity Framework (EF)
    - Entity Framework simplifies access to stored data by using and referenced .NET objects instead of writing out SQL queries to interact with our tables. This allows us to use our mapped objects to handle the majority of our database interactivity.
- What is Blazor and what is it’s purpose?
    - Blazor is a full-stack web UI framework
    - Allows us to reuse existing component models, greatly reducing the amount of code needed to complete large scale projects
    - Allows great flexibility while using C# to drive our html code
    - Can still use MVC, Razor Pages and JavaScript.
    - It’s the best of ALL worlds!

## Slides

- [CSHARP ASP.NET Overview](CSharp-presentation.odp)
