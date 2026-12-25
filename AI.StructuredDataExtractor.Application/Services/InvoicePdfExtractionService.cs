using AI.StructuredDataExtractor.Application.Abstractions;
using AI.StructuredDataExtractor.Application.Exceptions;
using AI.StructuredDataExtractor.Application.Models;

namespace AI.StructuredDataExtractor.Application.Services;
public sealed class InvoicePdfExtractionService(IInvoiceDocumentAnalyzer documentAnalyzer): IInvoicePdfExtractionService
{
    private readonly IInvoiceDocumentAnalyzer _documentAnalyzer = documentAnalyzer ?? throw new ArgumentNullException(nameof(documentAnalyzer));
    public async Task<InvoiceExtractionResult> ExtractAsync(byte[] documentContent, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(documentContent);
        if (documentContent.Length == 0)
            throw new ArgumentException("Le document PDF ne peut pas être vide.", nameof(documentContent));

        var result = await _documentAnalyzer.AnalyzeAsync(documentContent, cancellationToken);
        if (string.IsNullOrWhiteSpace(result.InvoiceNumber) &&
            string.IsNullOrWhiteSpace(result.Supplier) &&
            string.IsNullOrWhiteSpace(result.Customer) &&
            result.InvoiceDate is null &&
            result.Subtotal is null &&
            result.TaxAmount is null &&
            result.TotalAmount is null)
        {
            throw new InvoiceDataNotFoundException();
        }

        if (result.TotalAmount is < 0 ||
            result.Subtotal is < 0 ||
            result.TaxAmount is < 0)
        {
            throw new InvalidOperationException("Les montants extraits ne peuvent pas être négatifs.");
        }

        return result;
    }
}