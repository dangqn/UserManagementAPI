using UserManagementAPI.Models;
using UserManagementAPI.Services;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Middleware order is critical:
// 1. Exception handling - catches all exceptions from subsequent middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. Authentication - validates tokens before processing requests
app.UseMiddleware<TokenAuthenticationMiddleware>();

// 3. Logging - logs authenticated requests and responses
app.UseMiddleware<RequestLoggingMiddleware>();

// User Management CRUD Endpoints

// GET: Retrieve all users
app.MapGet("/api/users", (IUserService userService) =>
{
    var users = userService.GetAllUsers();
    return Results.Ok(users);
})
.WithName("GetAllUsers")
.WithTags("Users");

// GET: Retrieve a specific user by ID
app.MapGet("/api/users/{id:int}", (int id, IUserService userService) =>
{
    var user = userService.GetUserById(id);
    return user is not null ? Results.Ok(user) : Results.NotFound(new { message = $"User with ID {id} not found." });
})
.WithName("GetUserById")
.WithTags("Users");

// POST: Add a new user
app.MapPost("/api/users", (User user, IUserService userService) =>
{
    if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
    {
        return Results.BadRequest(new { message = "Name and Email are required." });
    }

    var createdUser = userService.CreateUser(user);
    return Results.Created($"/api/users/{createdUser.Id}", createdUser);
})
.WithName("CreateUser")
.WithTags("Users");

// PUT: Update an existing user's details
app.MapPut("/api/users/{id:int}", (int id, User user, IUserService userService) =>
{
    if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
    {
        return Results.BadRequest(new { message = "Name and Email are required." });
    }

    var updatedUser = userService.UpdateUser(id, user);
    return updatedUser is not null ? Results.Ok(updatedUser) : Results.NotFound(new { message = $"User with ID {id} not found." });
})
.WithName("UpdateUser")
.WithTags("Users");

// DELETE: Remove a user by ID
app.MapDelete("/api/users/{id:int}", (int id, IUserService userService) =>
{
    var deleted = userService.DeleteUser(id);
    return deleted ? Results.NoContent() : Results.NotFound(new { message = $"User with ID {id} not found." });
})
.WithName("DeleteUser")
.WithTags("Users");

// TEST: Endpoint to test exception handling middleware
app.MapGet("/api/test/exception", () =>
{
    throw new InvalidOperationException("This is a test exception to verify the exception handling middleware.");
})
.WithName("TestException")
.WithTags("Testing");

// TEST: Endpoint to test divide by zero exception
app.MapGet("/api/test/divide-by-zero", () =>
{
    int zero = 0;
    int result = 100 / zero; // This will throw DivideByZeroException
    return Results.Ok(result);
})
.WithName("TestDivideByZero")
.WithTags("Testing");

app.Run();
