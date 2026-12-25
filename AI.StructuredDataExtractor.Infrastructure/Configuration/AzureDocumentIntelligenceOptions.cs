namespace AI.StructuredDataExtractor.Infrastructure.Configuration;
public sealed class AzureDocumentIntelligenceOptions
{
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string InvoiceModelId { get; set; } = string.Empty;
    public long MaxUploadSizeBytes { get; set; }
}