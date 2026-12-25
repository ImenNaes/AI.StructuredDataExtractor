using AI.StructuredDataExtractor.Application.Abstractions;
using AI.StructuredDataExtractor.Infrastructure.Configuration;
using AI.StructuredDataExtractor.Infrastructure.DocumentIntelligence;
using Azure;
using Azure.AI.DocumentIntelligence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AI.StructuredDataExtractor.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Azure Document Intelligence
        services.Configure<AzureDocumentIntelligenceOptions>(
            configuration.GetSection(nameof(AzureDocumentIntelligenceOptions)));

        // Document Intelligence client
        services.AddSingleton<DocumentIntelligenceClient>(serviceProvider =>
        {
            var options = serviceProvider
                .GetRequiredService<IOptions<AzureDocumentIntelligenceOptions>>()
                .Value;

            return new DocumentIntelligenceClient(
                new Uri(options.Endpoint),
                new AzureKeyCredential(options.ApiKey));
        });
        services.AddScoped<IInvoiceDocumentAnalyzer, AzureInvoiceDocumentAnalyzer>();
        return services;
    }
}