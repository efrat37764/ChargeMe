using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

var imagesFolder = builder.Configuration["ImagesFolder"] ?? "../Images";
var imagesFolderPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, imagesFolder));
Directory.CreateDirectory(imagesFolderPath);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is missing. Set the environment variable ConnectionStrings__DefaultConnection.");

builder.Services.AddDbContext<ChargeMeDB>(options =>
    options.UseSqlServer(connectionString));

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
builder.Services.AddSingleton<IImageService>(new ImageService(imagesFolderPath));

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imagesFolderPath),
    RequestPath = "/images"
});

app.UseAuthorization();

app.MapControllers();

app.Run();
