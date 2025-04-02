using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using TrazoApi.Application.Settings;
using TrazoApi.Core.Settings;
using TrazoApi.Data;
using TrazoApi.Data.Seeds.Fake;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("SqlServerConnection");

// Database
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.CommandTimeout(60);
    }));

//Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//dependences
builder.Services.AddCoreServices();
builder.Services.AddApplicationServices();

// Automapper
builder.Services.AddAutoMapper(typeof(Program));

// seeds
builder.Services.AddTransient<SeedFake>();

// swagger
builder.Services.AddSwaggerGen(c =>
{
  c.SwaggerDoc("v1", new OpenApiInfo { Title = "LMS API's", Version = "v1" });
  c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
  {
    Description = @"JWT Token usar Bearer {token}",
    Name = "Authorization",
    In = ParameterLocation.Header,
    Type = SecuritySchemeType.Http,
    Scheme = "bearer",
    BearerFormat = "JWT"
  });
  c.AddSecurityRequirement(new OpenApiSecurityRequirement()
      {
        {
          new OpenApiSecurityScheme
          {
            Reference = new OpenApiReference
              {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
              },
            },
            new List<string>() { }
          }
        });
  //TODO: implementar      
  //var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
  //c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});


//Clodinary
builder.Services.Configure<CloudinarySetting>
  (builder.Configuration.GetSection("CloudinarySettings"));

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI(c =>
  {
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Taskman API V1");
    // c.RoutePrefix = string.Empty;
    c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
  });
}

// seeds
using (var scope = app.Services.CreateScope())
{
  var services = scope.ServiceProvider;
  var seeder = services.GetRequiredService<SeedFake>();
  seeder.SeedAll();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
