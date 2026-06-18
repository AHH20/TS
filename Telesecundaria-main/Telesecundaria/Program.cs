using Microsoft.EntityFrameworkCore;
using Telesecundaria.Persistence;
using Telesecundaria.Repositories.Implementations;
using Telesecundaria.Repositories.Interfaces;
using Telesecundaria.Services.Implementations;
using Telesecundaria.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//Base de datos
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnectionString"))
           .LogTo(Console.WriteLine, LogLevel.Information)
           .EnableSensitiveDataLogging()
);
//Repositorios
builder.Services.AddScoped<IExpedientesRepository, ExpedientesRepository>();
builder.Services.AddScoped<IEmpleadosRepository, EmpleadosRepository>();
builder.Services.AddScoped<IRolesRepository, RolesRepository>();
builder.Services.AddScoped<IEmpleadoRolRepository, EmpleadoRolRepository>();
builder.Services.AddScoped<IDocumentosRepository, DocumentosRepository>();
builder.Services.AddScoped<IUsuariosRepository, UsuariosRepository>();


//Servicios
builder.Services.AddScoped<IExpedienteService, ExpedienteService>();
builder.Services.AddScoped<IEmpleadoServices, EmpleadoServices>();
builder.Services.AddScoped<IRolesService, RolesServices>();
builder.Services.AddScoped<IEmpleadoRolService, EmpleadoRolService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IDocumentoServices, DocumentoServices>();
builder.Services.AddScoped<IUsuarioServices, UsuarioServices>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseStaticFiles();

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
