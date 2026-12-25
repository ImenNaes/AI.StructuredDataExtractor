namespace AI.StructuredDataExtractor.Application.Models;
public sealed record InvoiceExtractionResult
{
    public string? InvoiceNumber { get; init; }
    public string? Supplier { get; init; }
    public string? Customer { get; init; }
    public string? InvoiceDate { get; init; }
    public decimal? Subtotal { get; init; }
    public decimal? TaxAmount { get; init; }
    public decimal? TotalAmount { get; init; }
    public string? Currency { get; init; }
}