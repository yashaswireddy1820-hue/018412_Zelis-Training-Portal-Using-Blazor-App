using Microsoft.AspNetCore.Authentication.JwtBearer;

using Microsoft.IdentityModel.Tokens;

using System.Text;

using System.Text.Json.Serialization;

using UserLibrary.Repos;

namespace UserWebApi

{

    public class Program

    {

        public static void Main(string[] args)

        {

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers().AddJsonOptions(options =>

            {

                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;

            });


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>

            {

                options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme

                {

                    Name = "Authorization",

                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,

                    Scheme = "Bearer",

                    BearerFormat = "JWT",

                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,

                    Description = "JWT Authorization header using the Bearer scheme."

                });

                options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement {

                    {

                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme {

                            Reference = new Microsoft.OpenApi.Models.OpenApiReference {

                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,

                                Id = "Bearer"

                            }

                        },

                        new string[] {}

                    }

                });

            });

            // JWT authentication

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

                .AddJwtBearer(options =>

                {

                    options.TokenValidationParameters = new TokenValidationParameters

                    {

                        ValidateIssuer = false,

                        ValidateAudience = false,

                        ValidateLifetime = true,

                        ValidateIssuerSigningKey = true,

                        IssuerSigningKey = new SymmetricSecurityKey(

                            Encoding.UTF8.GetBytes("im yashaswi working in zelis "))

                    };

                });

            builder.Services.AddScoped<IUserRepository, EFUserRepository>();

            builder.Services.AddCors(options =>

            {

                options.AddPolicy("MyPolicy", policy =>

                {

                    policy.AllowAnyOrigin()

                          .AllowAnyHeader()

                          .AllowAnyMethod();

                });

            });

            var app = builder.Build();


            if (app.Environment.IsDevelopment())

            {

                app.UseSwagger();

                app.UseSwaggerUI();

            }

            app.UseCors("MyPolicy");

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();

        }

    }

}
 