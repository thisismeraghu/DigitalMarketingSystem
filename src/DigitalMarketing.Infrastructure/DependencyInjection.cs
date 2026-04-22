using DigitalMarketing.Application.Common.Interfaces;
using DigitalMarketing.Domain.Interfaces;
using DigitalMarketing.Infrastructure.BackgroundJobs;
using DigitalMarketing.Infrastructure.ExternalApis;
using DigitalMarketing.Infrastructure.Persistence;
using DigitalMarketing.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DigitalMarketing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IAdRepository, AdRepository>();
        services.AddScoped<ILeadRepository, LeadRepository>();
        services.AddScoped<IPlatformRepository, PlatformRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddHttpClient<LinkedInApiClient>();
        services.AddHttpClient<WhatsAppApiClient>();
        services.AddHttpClient<InstagramApiClient>();

        services.AddScoped<IPlatformApiClientFactory, PlatformApiClientFactory>();
        services.AddScoped<IWebhookSignatureValidator, WebhookSignatureValidator>();

        services.AddHostedService<AdStatsSyncJob>();

        return services;
    }
}
