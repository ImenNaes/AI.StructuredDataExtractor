using AI.StructuredDataExtractor.Application.Abstractions;
using AI.StructuredDataExtractor.Application.Models;
using AI.StructuredDataExtractor.Infrastructure.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AI.StructuredDataExtractor.Api.Controllers;
[ApiController]
[Route("api/invoice-extraction")]
[Produces("application/json")]
public sealed class InvoiceExtractionController : ControllerBase
{
    private readonly IInvoicePdfExtractionService _pdfExtractionService;
    private readonly AzureDocumentIntelligenceOptions _documentOptions;
    public InvoiceExtractionController(IInvoicePdfExtractionService pdfExtractionService, IOptions<AzureDocumentIntelligenceOptions> documentOptions)
    {
        _pdfExtractionService = pdfExtractionService ?? throw new ArgumentNullException(nameof(pdfExtractionService));
        _documentOptions = documentOptions?.Value ?? throw new ArgumentNullException(nameof(documentOptions));
    }

    [HttpPost("extract-pdf")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(InvoiceExtractionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<ActionResult<InvoiceExtractionResult>> ExtractPdfAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest("Un fichier PDF est obligatoire.");

        var maxSize = _documentOptions.MaxUploadSizeBytes;
        if (file.Length > maxSize)
            return StatusCode(StatusCodes.Status413PayloadTooLarge, "Le fichier PDF dépasse la taille autorisée.");

        if (!string.Equals(Path.GetExtension(file.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Seuls les fichiers PDF sont acceptés.");

        using var stream = new MemoryStream();
        await file.CopyToAsync(stream, cancellationToken);
        var documentContent = stream.ToArray();
        if (documentContent.Length < 5 ||
            documentContent[0] != (byte)'%' ||
            documentContent[1] != (byte)'P' ||
            documentContent[2] != (byte)'D' ||
            documentContent[3] != (byte)'F' ||
            documentContent[4] != (byte)'-')
        {
            return BadRequest("Le contenu du fichier n'est pas un PDF valide.");
        }
        var result = await _pdfExtractionService.ExtractAsync(documentContent, cancellationToken);
        return Ok(result);
    }
}