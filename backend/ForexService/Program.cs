using System.Text;
using ForexService.Data;
using ForexService.Middleware;
using ForexService.Repositories;
using ForexService.Repositories.Interfaces;
using ForexService.Services;
using ForexService.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;

namespace ForexService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File("logs/forex-.log", rollingInterval: RollingInterval.Day)
                .CreateBootstrapLogger();

            try
            {
                Log.Information("Starting ForexService API");
                var builder = WebApplication.CreateBuilder(args);

                builder.Host.UseSerilog((ctx, services, config) =>
                    config.ReadFrom.Configuration(ctx.Configuration)
                          .WriteTo.Console()
                          .WriteTo.File("logs/forex-.log", rollingInterval: RollingInterval.Day));

                // PostgreSQL
                builder.Services.AddDbContext<AppDbContext>(options =>
                    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

                // JWT Authentication
                var jwtKey = builder.Configuration["Jwt:Key"]!;
                builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                    .AddJwtBearer(options =>
                    {
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,
                            ValidIssuer = builder.Configuration["Jwt:Issuer"],
                            ValidAudience = builder.Configuration["Jwt:Audience"],
                            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                        };
                    });

                builder.Services.AddAuthorization();

                // CORS
                builder.Services.AddCors(options =>
                    options.AddPolicy("ForexCors", policy =>
                        policy.WithOrigins("http://localhost:4200")
                              .AllowAnyMethod()
                              .AllowAnyHeader()));

                builder.Services.AddControllers();

                // Swagger with JWT support
                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ForexService API", Version = "v1" });
                    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "Bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "Enter JWT token"
                    });
                    c.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                            },
                            []
                        }
                    });
                });

                // Register services and repositories (will be added in Part 2+)
                RegisterServices(builder.Services);

                var app = builder.Build();

                // Auto-migrate on startup
                using (var scope = app.Services.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    db.Database.Migrate();
                }

                app.UseMiddleware<ExceptionMiddleware>();

                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI(c =>
                    {
                        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ForexService API V1");
                        c.RoutePrefix = string.Empty;
                    });
                }

                app.UseSerilogRequestLogging();
                if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();
                app.UseCors("ForexCors");
                app.UseAuthentication();
                app.UseAuthorization();
                app.MapControllers();
                app.Run("http://localhost:5105");
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "ForexService API failed to start");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICurrencyRepository, CurrencyRepository>();
            services.AddScoped<ICurrencyService, CurrencyService>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IAdminRepository, AdminRepository>();
            services.AddScoped<IReportService, ReportService>();
        }
    }
}
