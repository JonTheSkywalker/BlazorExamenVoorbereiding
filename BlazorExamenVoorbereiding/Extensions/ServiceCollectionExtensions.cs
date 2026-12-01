using BlazorExamenVoorbereiding.DataContext;
using BlazorExamenVoorbereiding.Services;
using BlazorExamenVoorbereiding.Services.Authentication;
using BlazorExamenVoorbereiding.Services.Authentications;
using BlazorExamenVoorbereiding.Utilities;
using BlazorExamenVoorbereiding.Services.Email;
using BlazorExamenVoorbereiding.Services.Authentications;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MudBlazor;
using MudBlazor.Services;
using MudBlazor.Translations;
using System.Text;

namespace BlazorExamenVoorbereiding.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddLocalizationServices(this IServiceCollection services)
        {
            services
                .AddMudTranslations()
                //.AddTransient<MudLocalizer, Localizer>()
                //.AddSingleton<IApplicationResourceManager, ApplicationResourceManager>()
                //.AddSingleton<IApplicationResource, ApplicationResource>()
                .AddLocalization(options => options.ResourcesPath = "Resources");
            
            return services;
        }
        public static IServiceCollection AddAuthenticationAndAuthorizationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddSingleton<HashingHelper>()
                .AddScoped<IJwtService, JwtService>()
                .AddCircuitServicesAccessor()
                .AddCascadingAuthenticationState()
                .AddScoped<AuthenticationStateProvider, PersistingAuthenticationStateProvider>()
                .AddScoped<AuthenticationStateService>()
                .AddAuthorization()
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                        .AddJwtBearer(
                            o =>
                            {
                                var signingKey = configuration["Authentication:Bearer:SigningKey"];
                                SecurityKey? key = null;
                                if (!string.IsNullOrWhiteSpace(signingKey))
                                {
                                    key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(signingKey));
                                }
                                o.TokenValidationParameters.IssuerSigningKey = key;
                                o.TokenValidationParameters.ValidateIssuerSigningKey = key is not null;
                                o.TokenValidationParameters.ValidateLifetime = true;
                                o.TokenValidationParameters.ClockSkew = TimeSpan.FromSeconds(60);
                                o.TokenValidationParameters.ValidAudience = null;
                                o.TokenValidationParameters.ValidateAudience = false;
                                o.TokenValidationParameters.ValidIssuer = null;
                                o.TokenValidationParameters.ValidateIssuer = false;
                                o.MapInboundClaims = false;
                                o.TokenValidationParameters.ValidateAudience = o.TokenValidationParameters.ValidAudience is not null;
                                o.TokenValidationParameters.ValidateIssuer = o.TokenValidationParameters.ValidIssuer is not null;
                            });

            return services;
        }
        public static IServiceCollection AddDBService(this IServiceCollection services, IConfiguration configuration)
        {
            services
                .AddDbContext<AppDataContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")))
                ;

            return services;
        }
        public static IServiceCollection AddApplicationSevice(this IServiceCollection services)
        {
            services.AddScoped<ThemeService>()
                ;

            services.AddMudServices()
                    .AddScoped<IUserService, UserService>()
                    .AddScoped<IPasswordHistoryService, PasswordHistoryService>()
                    .AddScoped<ITokenService, TokenService>()
                    .AddScoped<ILoginService, LoginService>()
                    .AddScoped<IRoleService, RoleService>()
                    .AddScoped<IEmailService, EmailService>()
                    .AddScoped<ItwofactorService, twofactorService>();
            return services;
        }
        public static IServiceCollection AddClients(this IServiceCollection services, IConfiguration configuration)
        {
            return services;
        }
        public static IServiceCollection AddRequiredMudServices(this IServiceCollection services)
        {
            services
                .AddMudServices()
                .AddMudBlazorDialog();
            return services;
        }
    }
}
