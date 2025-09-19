using ApiPro.Dtos.CategoryDtos;
using ApiPro.Mapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using MicroElements.Swashbuckle.FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
    // Add FV
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

builder.Services.AddAutoMapper(opt =>
{
    opt.AddMaps(typeof(MapProfile));
}
)
;

builder.Services.AddFluentValidationRulesToSwagger();

// Add FV validators
builder.Services.AddValidatorsFromAssemblyContaining<CategoryCreateDto>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApiDbContext>(opt =>
           opt.UseSqlServer("Server=.\\SQLEXPRESS;Database=ApiPro;Trusted_Connection=True;TrustServerCertificate=True;"));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
