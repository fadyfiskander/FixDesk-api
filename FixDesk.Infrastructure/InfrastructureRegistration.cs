using FixDesk.Application.Brands.Contracts;
using FixDesk.Application.Categories.Contracts;
using FixDesk.Application.Common.Abstractions;
using FixDesk.Application.Common.Interfaces;
using FixDesk.Application.Customers.Contracts;
using FixDesk.Application.Devices.Contracts;
using FixDesk.Application.Identity.Contracts;
using FixDesk.Application.RepairTickets;
using FixDesk.Application.RepairTickets.Contracts;
using FixDesk.Application.Technicians.Contracts;
using FixDesk.Domain.Brands.Repositories;
using FixDesk.Domain.Categories.Repositories;
using FixDesk.Domain.Customers.Repositories;
using FixDesk.Domain.Devices.Repositories;
using FixDesk.Domain.Identity.Repositories;
using FixDesk.Domain.RepairTickets.Repositories;
using FixDesk.Domain.Technicians.Repositories;
using FixDesk.Infrastructure.Authentication;
using FixDesk.Infrastructure.Persistence;
using FixDesk.Infrastructure.Repositories.Commands;
using FixDesk.Infrastructure.Repositories.Queries;
using FixDesk.Infrastructure.Services;
using Identity.Infrastructure.Services;
using Infrastructure.Identity;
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

            // Session context: the single, safe source of the current user/role for
            // every use case and repository.
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserContext, CurrentUserContext>();

            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IDeviceRepository, DeviceRepository>();
            services.AddScoped<IBrandRepository, BrandRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITechnicianRepository, TechnicianRepository>();
            services.AddScoped<IRepairTicketRepository, RepairTicketRepository>();

            // Application persistence boundary + ticket numbering.
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ITicketNumberSequence, TicketNumberSequence>();

            // ===== Read side (Dapper -> DTOs of the Application layer) =====
            // SQLite stores Guid/DateTime/bool/enum with EF Core's converters; Dapper needs
            // the matching handlers to map a row straight to a DTO record.
            DapperConfiguration.Register();

            services.AddScoped<ICustomerQueryRepository, CustomerQueryRepository>();
            services.AddScoped<IDeviceQueryRepository, DeviceQueryRepository>();
            services.AddScoped<IBrandQueryRepository, BrandQueryRepository>();
            services.AddScoped<ICategoryQueryRepository, CategoryQueryRepository>();
            services.AddScoped<IUserQueryRepository, UserQueryRepository>();
            services.AddScoped<ITechnicianQueryRepository, TechnicianQueryRepository>();
            services.AddScoped<IRepairTicketQueryRepository, RepairTicketQueryRepository>();

            // Child collections are also readable on their own (for screens that do not
            // need the whole ticket); the ticket detail itself reads them in one round trip.
            services.AddScoped<ITicketQuoteQueryRepository, TicketQuoteQueryRepository>();
            services.AddScoped<IPaymentQueryRepository, PaymentQueryRepository>();
            services.AddScoped<ITicketNoteQueryRepository, TicketNoteQueryRepository>();
            services.AddScoped<ITicketStatusHistoryQueryRepository, TicketStatusHistoryQueryRepository>();

            services.AddScoped<ISettingsService, SettingsService>();

            return services;
        }
    }
}
