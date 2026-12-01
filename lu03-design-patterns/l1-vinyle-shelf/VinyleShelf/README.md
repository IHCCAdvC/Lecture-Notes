# Vinyl Shelf Example

This is an example used in Unit 2.5 to show design patterns.

## Create the Projects

<!-- TODO remove all async methods -->

Dotnet backend

```bash
#Create the Solution
dotnet new sln -n VinylShelf

# Web API
dotnet new webapi -n VinylShelf.Api --use-controllers

# Class Library
dotnet new classlib -n VinylShelf.Core

#projects to the Solution (.slnx)
dotnet sln add VinylShelf.Api
dotnet sln add VinylShelf.Core

# API "see" the Class Library
dotnet add VinylShelf.Api reference VinylShelf.Core
```

Svelte Front End

```bash
npx sv create vinyl-web
cd vinyl-web
npm install
```

## Core

```bash
cd VinylShelf.Core
rm Class1.cs
mkdir Models Interfaces Repositories Services Data
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
```

- Create Models
- Create DBContext, Repository
- Create Services
- Wire CS

Build It to make sure there are no errors.
The Class Library `core` will never be ran.

```bash
dotnet build
```

## API

```bash
# Add Scalar (OpenAPI UI)
dotnet add package Microsoft.AspNetCore.OpenApi
dotnet add package Scalar.AspNetCore
```

- Create Controller
- Wire up `program.cs`.

> We Don't need to do a DB migration bc `EnsureCreated()`

### Running the API

Run only the API and go to the OpenAPI UI

```bash
cd VinylShelf.Api
dotnet run
```

- Go to: http://localhost:5224/scalar/
    - And then: http://localhost:5224/openapi/v1.json

## Svelte Front End

Generate all the HTTP fetch logic automatically with HeyAPI

```bash
npm install @hey-api/openapi-ts -D
npm install @hey-api/client-fetch
npx openapi-ts -i http://localhost:5224/openapi/v1.json -o src/lib/api  #change port
```

- Build out [`+page.svelte`](vinyl-web/src/routes/+page.svelte)
- Run the App `npm run dev`
- Show off all the generated code in `/lib`
