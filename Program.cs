using DashboardContactsApi.Interfaces;
using DashboardContactsApi.Services;
using DashboardContactsApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddScoped<IDashboardService,DashboardService>();
builder.Services.AddScoped<IDashboardRepository,DashboardRepository>();  

//Adding Data Source configuration
builder.Services.AddNpgsqlDataSource(
    builder.Configuration.GetConnectionString("DashboardConnection")!,
    serviceKey:"Dashboard"
    );

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();