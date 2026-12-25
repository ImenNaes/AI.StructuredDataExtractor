using AI.StructuredDataExtractor.Application.Models;

namespace AI.StructuredDataExtractor.Application.Abstractions;
public interface IInvoicePdfExtractionService
{
    Task<InvoiceExtractionResult> ExtractAsync(byte[] documentContent, CancellationToken cancellationToken = default);
}