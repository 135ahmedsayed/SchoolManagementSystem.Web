
using System.Text;
using Domain.Contract;
using Domain.Models.IdentityModule;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Presentation.Data;
using Presistance.Data.DataSeed.IdentitySeed;
using Presistance.Data.DataSeed;
using Presistance.Repositories;
using SchoolSystem.Web.Factories;
using SchoolSystem.Web.Middlewares;
using Services;
using Services.DependencyInjection;
using Shared.DTOs.Jwt;
using Presistance.Data.DataSeed.DepartmentAndGradeSeed;
using Microsoft.OpenApi.Models;

namespace SchoolSystem.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(option =>
            {
                option.SwaggerDoc("v1", new OpenApiInfo { Title = "School_Management_System API", Version = "v1" });
                option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n ",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT"
                });
                option.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type= ReferenceType.SecurityScheme,
                                Id= "Bearer"
                            }
                        },
                        new string[]{}
                    }
                });
            });
            //Validation (400 bad Request)
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = ApiResponseFactory.CustomValidationErrorResponse;
            });
            //__________________________
            /// Configuration AppSettings
            builder.Services.AddDbContext<SchoolDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            /// configuration dto<Jwt>
            builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("JWTOptions"));
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    var jwt = builder.Configuration.GetSection("JwtOptions")
                    .Get<JwtOptions>();
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwt.Issuer,
                        ValidAudience = jwt.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    };
                });
            builder.Services.AddAuthorization();
            ////////////////////////////
            /// Dependency Injection for Interfaces and Repositories , autoMapper
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddApplicationServices();
            ///
            builder.Services.AddScoped<SeedRolesAndAdmin>();
            builder.Services.AddScoped<IDataSeeding, DataSeeding>();

            // Dependency Injection for Identity (Auth)
            builder.Services.AddIdentity<User, Role>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 6;
            }).AddEntityFrameworkStores<SchoolDbContext>()
            .AddDefaultTokenProviders();


            ////
            var app = builder.Build();
            /// create service for Identity (Auth)
            


            using (var scope = app.Services.CreateScope())
            {
                var objectOfDataSeeding = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
                objectOfDataSeeding.SeedData();
                var services = scope.ServiceProvider;
                var seed = services.GetRequiredService<SeedRolesAndAdmin>();

                await seed.SeedAsync();
            }
            //////////
            ///Midllewares
            ///handle exceptions(Custom) 404 Not Found And 500 internal Server Error
            app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
            // Configure the HTTP request pipeline.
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
        }
    }
}
