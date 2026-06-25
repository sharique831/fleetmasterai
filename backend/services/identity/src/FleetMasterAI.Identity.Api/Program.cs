var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();
builder.Services.AddRateLimiter(options => options.RejectionStatusCode = StatusCodes.Status429TooManyRequests);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseRateLimiter();

app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

app.MapGroup("/api/v1/identity").MapGet("/roles", () => Results.Ok(new[]
{
    "Super Admin",
    "Operations Manager",
    "Fleet Manager",
    "Driver",
    "Customer",
    "Finance"
}));

app.Run();
