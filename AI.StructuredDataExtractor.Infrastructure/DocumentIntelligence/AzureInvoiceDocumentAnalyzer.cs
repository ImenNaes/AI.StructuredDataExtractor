using AI.StructuredDataExtractor.Application.Abstractions;
using AI.StructuredDataExtractor.Application.Models;
using AI.StructuredDataExtractor.Infrastructure.Configuration;
using Azure;
using Azure.AI.DocumentIntelligence;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace AI.StructuredDataExtractor.Infrastructure.DocumentIntelligence;
public sealed class AzureInvoiceDocumentAnalyzer(DocumentIntelligenceClient client, IOptions<AzureDocumentIntelligenceOptions> options) : IInvoiceDocumentAnalyzer
{
    private readonly DocumentIntelligenceClient _client = client ?? throw new ArgumentNullException(nameof(client));
    private readonly AzureDocumentIntelligenceOptions _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    public async Task<InvoiceExtractionResult> AnalyzeAsync(byte[] documentContent, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(documentContent);
        var operation = await _client.AnalyzeDocumentAsync(
            WaitUntil.Completed,
            _options.InvoiceModelId,
            BinaryData.FromBytes(documentContent),
            cancellationToken);

        var analysis = operation.Value;
        var invoice = analysis.Documents.FirstOrDefault() ?? throw new InvalidOperationException("Aucune facture n'a été détectée dans le PDF.");
        var fields = invoice.Fields;
        var totalAmount = GetAmount(fields, "InvoiceTotal");
        var subtotal = GetAmount(fields, "SubTotal");
        var taxAmount = GetAmount(fields, "TotalTax");

        return new InvoiceExtractionResult
        {
            InvoiceNumber = GetString(fields, "InvoiceId"),
            Supplier = GetString(fields, "VendorName"),
            Customer = GetString(fields, "CustomerName"),
            InvoiceDate = GetDate(fields, "InvoiceDate"),
            Subtotal = subtotal,
            TaxAmount = taxAmount,
            TotalAmount = totalAmount,
            Currency = GetCurrency(fields)
        };
    }

    private static string? GetString(IReadOnlyDictionary<string, DocumentField> fields, string fieldName)
    {
        if (!fields.TryGetValue(fieldName, out var field))
            return null;

        return field.FieldType == DocumentFieldType.String ? field.ValueString: null;
    }

    private static string? GetDate(IReadOnlyDictionary<string, DocumentField> fields, string fieldName)
    {
        if (!fields.TryGetValue(fieldName, out var field))
            return null;

        if (field.FieldType != DocumentFieldType.Date || !field.ValueDate.HasValue)
            return null;

        return field.ValueDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private static decimal? GetAmount(IReadOnlyDictionary<string, DocumentField> fields, string fieldName)
    {
        if (!fields.TryGetValue(fieldName, out var field))
            return null;

        if (field.FieldType != DocumentFieldType.Currency || field.ValueCurrency is null)
            return null;

        return Convert.ToDecimal(field.ValueCurrency.Amount);
    }

    private static string? GetCurrency(IReadOnlyDictionary<string, DocumentField> fields)
    {
        foreach (var fieldName in new[]
        {
            "InvoiceTotal",
            "SubTotal",
            "TotalTax"
        })
        {
            if (fields.TryGetValue(fieldName, out var field) && field.FieldType == DocumentFieldType.Currency && !string.IsNullOrWhiteSpace(field.ValueCurrency?.CurrencyCode))
                return field.ValueCurrency.CurrencyCode;
        }
        return null;
    }
}