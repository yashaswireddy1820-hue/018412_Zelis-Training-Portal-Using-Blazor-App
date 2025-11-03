using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text.Json.Serialization;
using TrainingLibrary.Repos;
using UserLibrary.Repos;

namespace TrainingWebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers().AddJsonOptions(options =>

            {

                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;

            });

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddScoped<ITrainingRepository, EFTrainingRepository>();
            builder.Services.AddScoped<ITraineeRepository, EFTraineeRepository>();
            builder.Services.AddScoped<IUserRepository, EFUserRepository>();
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

                {   new Microsoft.OpenApi.Models.OpenApiSecurityScheme {

                Reference = new Microsoft.OpenApi.Models.OpenApiReference {

                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,

                        Id = "Bearer"

                }

            },

            new string[] {}

    }

});

            });

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidAudience = "htps://www.yashu.com",
                    ValidIssuer = "htps://www.yashu.com",
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes("im yashaswi greater than james bond 0007"))
                };
            });
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyPolicy", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseAuthentication();
            app.UseCors("MyPolicy");
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

