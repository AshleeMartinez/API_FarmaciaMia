
using FarmaciaMia.DAO;
using FarmaciaMia.DAO.Interfaces;
using FarmaciaMia.Data;
using FarmaciaMia.Middleware;
using FarmaciaMia.Models;
using FarmaciaMia.Services;
using FarmaciaMia.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace FarmaciaMia
{
    public class Program
    {
        public static void Main(string[] args)
        {
            

            var builder = WebApplication.CreateBuilder(args);

            var jwtConfig = builder.Configuration.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwtConfig["Key"]!);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false; // Solo para desarrollo
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true, //  Impide que tokens expirados sean aceptados
                    ValidateIssuerSigningKey = true, // Verifica que el token fue firmado por ti
                    ValidIssuer = jwtConfig["Issuer"],
                    ValidAudience = jwtConfig["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero // sin margen extra de expiración
                };
            });

            builder.Services.AddSingleton<Conexion>();
            builder.Services.AddScoped<UsuarioDAO>();
            builder.Services.AddScoped<ClienteDAO>();
            builder.Services.AddScoped<ReportesDAO>();
            builder.Services.AddScoped<JwtService>();
            builder.Services.AddScoped<ClienteService>();
            builder.Services.AddScoped<IUsuarioService, UsuarioService>();
            // builder.Services.AddScoped<IRepository<Cliente>, ClienteDAO>();
            builder.Services.AddScoped<IRepository<Cliente>, ClienteDAO>();

            builder.Services.AddScoped<IService<Cliente>, ClienteService>();
            builder.Services.AddScoped<IReporteService, ReporteService>();





            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Sistema de Ventas API",
                    Version = "v1",
                    Description = "API para la gestión del Sistema de Ventas con autenticación JWT."
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "Autenticación JWT usando el esquema Bearer. Ejemplo: 'Bearer {token}'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new List<string>()
        }
    });
            });

            builder.Services.AddAuthorizationBuilder()
                .AddPolicy("Administrador", policy => policy.RequireRole("Administrador"))
                .AddPolicy("Vendedor", policy => policy.RequireRole("Vendedor"));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // Usar el middleware de excepciones
            app.UseMiddleware<ExceptionMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

