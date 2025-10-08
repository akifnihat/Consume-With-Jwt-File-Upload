using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace JWTFileUpload
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // HttpClient for MVC to call local API
            builder.Services.AddHttpClient("Api", client =>
            {
                client.BaseAddress = new Uri(builder.Configuration["App:BaseUrl"] ?? "https://localhost:5001/");
            });

            // Session for storing JWT token on MVC side
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession();

            // JWT Authentication
            var jwtSection = builder.Configuration.GetSection("Jwt");
            var secret = jwtSection["Key"] ?? "ThisIsADevOnlyVeryLongSecretKeyChangeMe";
            var issuer = jwtSection["Issuer"] ?? "JwtFileUploadIssuer";
            var audience = jwtSection["Audience"] ?? "JwtFileUploadAudience";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

            builder.Services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = issuer,
                        ValidAudience = audience,
                        IssuerSigningKey = key,
                        ClockSkew = TimeSpan.Zero
                    };
                });

            // Our simple in-memory data store and helpers
            builder.Services.AddSingleton<Services.InMemoryDataStore>();
            builder.Services.AddSingleton<Services.JwtTokenService>(sp => new Services.JwtTokenService(secret, issuer, audience));
            builder.Services.AddSingleton<Helpers.FileHelper>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseSession();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            // Default MVC route
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
