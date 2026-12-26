using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ChargeMeDB>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// הזרקת תלויות
// ===============DAL===============
builder.Services.AddScoped<IConnectorTypeRepository, ConnectorTypeRepository>();
builder.Services.AddScoped<IDeviationReportRepository, DeviationReportRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IChargingStationRepository, ChargingStationRepository>();

// ===============BLL===============
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IDeviationReportService, DeviationReportService>();
builder.Services.AddScoped<IConnectorTypeService, ConnectorTypeService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IChargingStationService, ChargingStationService>();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
