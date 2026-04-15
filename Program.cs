using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


var builder = WebApplication.CreateBuilder(args);

// 1. ADD THIS: This tells the app to look for your Controller classes
builder.Services.AddControllers();

// Add Swagger/OpenAPI support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. CONFIGURE THE APP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// We can keep this, but ensure you use HTTP in Thunder Client if it's acting up
app.UseHttpsRedirection();

app.UseAuthorization();

// 3. ADD THIS: This maps the routes defined in your Controllers [Route("api/[controller]")]
app.MapControllers();

app.Run();