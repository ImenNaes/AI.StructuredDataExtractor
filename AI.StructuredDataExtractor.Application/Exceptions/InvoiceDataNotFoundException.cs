namespace AI.StructuredDataExtractor.Application.Exceptions;
public sealed class InvoiceDataNotFoundException : Exception
{
    public InvoiceDataNotFoundException()
        : base("Aucune donnée de facture identifiable dans le document PDF.")
    {
    }
}