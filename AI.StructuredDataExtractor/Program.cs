using AI.StructuredDataExtractor.Api.ExceptionHandling;
using AI.StructuredDataExtractor.Application.Abstractions;
using AI.StructuredDataExtractor.Application.Services;
using AI.StructuredDataExtractor.Infrastructure;
using Azure.Identity;

var builder = WebApplication.CreateBuilder(args); 
if (builder.Environment.IsProduction())
{
    var keyVaultUri = builder.Configuration["AzureKeyVault:VaultUri"];
    if (string.IsNullOrWhiteSpace(keyVaultUri) ||
        !Uri.TryCreate(keyVaultUri, UriKind.Absolute, out var vaultUri) ||
        vaultUri.Scheme != Uri.UriSchemeHttps)
    {
        throw new InvalidOperationException("La configuration Azure Key Vault est manquante ou invalide.");
    }
    builder.Configuration.AddAzureKeyVault(vaultUri, new DefaultAzureCredential());
}

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddScoped<IInvoicePdfExtractionService, InvoicePdfExtractionService>();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
app.UseExceptionHandler();
app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "API v1");
});
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();