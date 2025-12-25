# UserManagementAPI

A comprehensive ASP.NET Core Web API for managing users with CRUD operations and custom middleware.

## Features

### CRUD Endpoints
- **GET** `/api/users` - Retrieve all users
- **GET** `/api/users/{id}` - Retrieve a specific user by ID
- **POST** `/api/users` - Create a new user
- **PUT** `/api/users/{id}` - Update an existing user
- **DELETE** `/api/users/{id}` - Delete a user by ID

### Custom Middleware
1. **Exception Handling Middleware** - Catches unhandled exceptions and returns consistent JSON error responses
2. **Token Authentication Middleware** - Validates authorization tokens (Bearer or plain format)
3. **Request Logging Middleware** - Logs HTTP method, request path, and response status code

### Valid Tokens
For testing purposes, the following tokens are pre-configured:
- `demo-token-123`
- `admin-token-456`
- `test-token-789`

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio Code or Visual Studio 2022

### Running the Application

1. Clone the repository
```bash
git clone <repository-url>
cd UserManagementAPI
```

2. Run the application
```bash
dotnet run
```

3. The API will start on `http://localhost:5083` (or the port specified in launchSettings.json)

### Testing the API

Use the included `UserManagement.http` file with the REST Client extension in VS Code, or use tools like Postman or curl.

Example request:
```http
GET http://localhost:5083/api/users
Authorization: Bearer demo-token-123
```

## Project Structure

```
UserManagementAPI/
├── Middleware/
│   ├── ExceptionHandlingMiddleware.cs
│   ├── TokenAuthenticationMiddleware.cs
│   └── RequestLoggingMiddleware.cs
├── Models/
│   └── User.cs
├── Services/
│   ├── IUserService.cs
│   └── UserService.cs
├── Program.cs
└── UserManagement.http
```

## Middleware Order

The middleware is configured in the following order for optimal functionality:
1. Exception Handling - Catches all exceptions
2. Authentication - Validates tokens
3. Logging - Logs authenticated requests

## Technologies Used

- ASP.NET Core 8.0
- Minimal API
- C# 12
