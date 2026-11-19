using FixDesk.Application.Brands.Contracts;
using FixDesk.Application.Categories.Contracts;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.Customers.Contracts;
using FixDesk.Application.Devices.Contracts;
using FixDesk.Application.Identity.Contracts;
using FixDesk.Application.RepairTickets;
using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.Settings.Contracts;
using FixDesk.Application.Technicians.Contracts;
using FixDesk.Domain.Brands.Repositories;
using FixDesk.Domain.Categories.Repositories;
using FixDesk.Domain.Customers.Repositories;
using FixDesk.Domain.Devices.Repositories;
using FixDesk.Domain.Identity.Repositories;
using FixDesk.Domain.RepairTickets.Repositories;
using FixDesk.Domain.Settings.Repositories;
using FixDesk.Domain.Technicians.Repositories;
using FixDesk.Infrastructure.Authentication;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Read;
using FixDesk.Infrastructure.Repositories.Write;
using FixDesk.Infrastructure.Services;
using Identity.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FixDesk.Infrastructure
{
    public static class InfrastructureRegistration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("SQLiteConnection")
                ?? throw new InvalidOperationException("Connection string 'SQLiteConnection' is not configured.");

            services.AddSingleton(typeof(IPasswordHasher<>), typeof(PasswordHasher<>));
            services.AddSingleton<ISqliteConnectionFactory>(new SqliteConnectionFactory(connectionString));

            services.AddDbContext<AppDbContext>(options =>
                options
                    .UseSqlite(connectionString)
                    .AddInterceptors(new SqlitePragmaConnectionInterceptor()));

            services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));


            #region Authentication (JWT Bearer)

            var jwtOptions = configuration
                .GetSection(JwtOptions.SectionName)
                .Get<JwtOptions>()
                ?? throw new InvalidOperationException("JWT configuration is missing.");

            if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey))
                throw new InvalidOperationException("JWT SecretKey is missing.");

            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOptions.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwtOptions.Audience,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromMinutes(1)
                    };
                });

            #endregion


            services.AddScoped<ITokenGenerator, TokenGenerator>();

            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IDeviceRepository, DeviceRepository>();
            services.AddScoped<IBrandRepository, BrandRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITechnicianRepository, TechnicianRepository>();
            services.AddScoped<IRepairTicketRepository, RepairTicketRepository>();
            services.AddScoped<IShopSettingsRepository, ShopSettingsRepository>();

            // Application persistence boundary + ticket numbering.
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ITicketNumberSequence, TicketNumberSequence>();

            // ===== Read side (Dapper -> DTOs of the Application layer) =====
            services.AddScoped<ICustomerQueryRepository, CustomerQueryRepository>();
            services.AddScoped<IDeviceQueryRepository, DeviceQueryRepository>();
            services.AddScoped<IBrandQueryRepository, BrandQueryRepository>();
            services.AddScoped<ICategoryQueryRepository, CategoryQueryRepository>();
            services.AddScoped<IUserQueryRepository, UserQueryRepository>();
            services.AddScoped<ITechnicianQueryRepository, TechnicianQueryRepository>();
            services.AddScoped<IShopSettingsQueryRepository, ShopSettingsQueryRepository>();
            services.AddScoped<IRepairTicketQueryRepository, RepairTicketQueryRepository>();

            // The ticket detail composes children through their concrete repositories,
            // so the interface registrations share the same instance per scope.
            services.AddScoped<TicketQuoteQueryRepository>();
            services.AddScoped<ITicketQuoteQueryRepository>(sp => sp.GetRequiredService<TicketQuoteQueryRepository>());
            services.AddScoped<PaymentQueryRepository>();
            services.AddScoped<IPaymentQueryRepository>(sp => sp.GetRequiredService<PaymentQueryRepository>());
            services.AddScoped<TicketNoteQueryRepository>();
            services.AddScoped<ITicketNoteQueryRepository>(sp => sp.GetRequiredService<TicketNoteQueryRepository>());
            services.AddScoped<TicketStatusHistoryQueryRepository>();
            services.AddScoped<ITicketStatusHistoryQueryRepository>(sp => sp.GetRequiredService<TicketStatusHistoryQueryRepository>());

            return services;
        }
    }
}
