using System.Security.Claims;
using System.Text;
using MedVoll.Web.Data;
using MedVoll.Web.Interfaces;
using MedVoll.Web.Repositories;
using MedVoll.Web.Services;
using MedVoll.WebAPI.Extensions;
using MedVoll.WebAPI.Models;
using MedVoll.WebAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("SqliteConnection");
builder.Services.AddDbContext<ApplicationDbContext>(x => x.UseSqlite(connectionString));

// builder
//     .Services.AddIdentity<VollMedUser, IdentityRole>(options =>
//         options.SignIn.RequireConfirmedAccount = true
//     )
//     .AddEntityFrameworkStores<ApplicationDbContext>()
//     .AddDefaultTokenProviders();

builder
    .Services.AddIdentityCore<VollMedUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddSignInManager<SignInManager<VollMedUser>>();

////////////////////// Swagger //////////////////////
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

////////////////////// Repositories e Services //////////////////////
builder.Services.AddTransient<IMedicoRepository, MedicoRepository>();
builder.Services.AddTransient<IConsultaRepository, ConsultaRepository>();
builder.Services.AddTransient<IMedicoService, MedicoService>();
builder.Services.AddTransient<IConsultaService, ConsultaService>();
builder.Services.AddScoped<TokenJWTService>();
builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAudience = builder.Configuration["JWTTokenConfiguration:Audience"],
            ValidIssuer = builder.Configuration["JWTTokenConfiguration:Issuer"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JWTKey:key"]!)
            ),
        };
        opt.TokenValidationParameters.RoleClaimType = ClaimTypes.Role;
    });

builder.Services.ConfigureSwagger();

////////////////////// Autorização (policies) //////////////////////
builder.Services.AddAuthorization(auth =>
{
    auth.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
    auth.AddPolicy("RH", policy => policy.RequireRole("RH"));
    auth.AddPolicy("Atendimento", policy => policy.RequireRole("Atendimento"));
    auth.AddPolicy(
        "EditorDeMedicos",
        policy =>
        {
            policy.RequireAssertion(handler =>
                handler.User.IsInRole("Admin") && handler.User.IsInRole("RH")
            );
        }
    );
});

// Remover cabeçalho Server
builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "OrigensEspecificas",
        policy =>
        {
            policy
                .WithOrigins("https://localhost:7156")
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        }
    );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseHsts(); //HSTS = HTTP Strict Transport Security

app.UseAuthentication();

app.UseAuthorization();

app.UseCors("OrigensEspecificas");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await IdentitySeeder.SeedUsersAsync(services);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro ao executar o Seeder: {ex.Message}");
    }
}

app.MapControllers();
app.Run();
