# Create a web API with MongoDB

Follow this tutorial: https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mongo-app?view=aspnetcore-10.0&tabs=visual-studio

## Install MongoDB

https://www.mongodb.com/docs/manual/tutorial/install-mongodb-community-with-docker/


```bash
docker pull mongodb/mongodb-community-server:latest
docker run --name mongodb -p 27017:27017 -d mongodb/mongodb-community-server:latest


## Create/Seed DB

Create DB called `BookStore` and a collection called `Books`. 

insert the following JSON

```json
[
  {
    "Name": "Design Patterns", 
    "Price": 54.93, 
    "Category": "Computers", 
    "Author": "Ralph Johnson"
  }, 
  { 
    "Name": "Clean Code", 
    "Price": 43.15, 
    "Category": "Computers",
    "Author": "Robert C. Martin"
  }
]
```

## Follow the tutorial

https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mongo-app?view=aspnetcore-9.0&tabs=visual-studio-code

## Test the Project

Open your browser to `http://localhost:[port]/api/books`.