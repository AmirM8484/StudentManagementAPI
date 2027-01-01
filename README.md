# Student Management Web API

## Project Description

This project is a simple Student Management Web API developed using C# and ASP.NET Core 7.

The main purpose of this project is to manage student information through HTTP requests.

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 7
- Visual Studio 2022
- Git and GitHub
- Swagger / OpenAPI

## Main Features

- Get all students
- Get student by ID
- Add a new student
- Update student information
- Delete a student
- Search students by name
- Filter students by major
- Calculate average grades
- Get student statistics
- Demonstrate HTTP error responses (400, 403, 404)

## Project Structure

```text
StudentManagementAPI
│
├── Controllers
│   ├── BaseApiController.cs
│   └── StudentController.cs
│
├── Models
│   └── Student.cs
│
├── Program.cs
├── WeatherForecast.cs
└── StudentManagementAPI.csproj
```

## How to Run

1. Clone the repository.
2. Open the solution in Visual Studio 2022.
3. Restore NuGet packages.
4. Run the project.
5. Open the Swagger page in your browser.

## API Testing

Swagger UI is used to test and execute the API endpoints.

## Data Storage

Student information is currently stored in an in-memory list. The data resets when the application restarts.

## Author

Amir