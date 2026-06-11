var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Ok(new
{
    message = "Registration API is running"
}))
.WithName("HealthCheck");

app.MapPost("/api/register", (Person person) =>
{
    if (string.IsNullOrWhiteSpace(person.FirstName) ||
        string.IsNullOrWhiteSpace(person.LastName) ||
        string.IsNullOrWhiteSpace(person.Email))
    {
        return Results.BadRequest(new
        {
            message = "First name, last name, and email are required."
        });
    }

    return Results.Ok(new RegistrationResponse(
        "Registration successful",
        person));
})
.WithName("RegisterPerson")
.WithOpenApi();

app.Run();

record Person(
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber);

record RegistrationResponse(
    string Message,
    Person Person);
