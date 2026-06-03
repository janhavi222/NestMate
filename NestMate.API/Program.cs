using NestMate.API.Extensions;
using NestMate.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ===== SERVICE REGISTRATION (Clean & Organized) =====
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddSwaggerDocumentation();
builder.Services.AddCorsPolicies();

// Controllers with global validation filter
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

var app = builder.Build();

// ===== MIDDLEWARE PIPELINE =====
// Order matters! Each middleware processes the request in this order.

// Global exception handler - catches all unhandled exceptions
app.UseMiddleware<ExceptionMiddleware>();

// Swagger (only in Development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "NestMate API v1");
        c.RoutePrefix = string.Empty; // Swagger at root URL
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

// Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
