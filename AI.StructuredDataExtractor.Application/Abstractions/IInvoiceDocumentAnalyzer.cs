using AI.StructuredDataExtractor.Application.Models;

namespace AI.StructuredDataExtractor.Application.Abstractions;
public interface IInvoiceDocumentAnalyzer
{
    Task<InvoiceExtractionResult> AnalyzeAsync(byte[] documentContent, CancellationToken cancellationToken = default);
}