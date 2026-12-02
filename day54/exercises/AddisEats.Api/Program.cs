
using AddisEats.Api.Services;
using AddisEats.Api.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Dependency Injection
builder.Services.AddScoped<IClock, SystemClock>();

// Payment provider
builder.Services.AddScoped<IPaymentProvider, CbeBirrProvider>();

// Delivery configuration
builder.Services.Configure<DeliveryOptions>(
    builder.Configuration.GetSection("Delivery"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
