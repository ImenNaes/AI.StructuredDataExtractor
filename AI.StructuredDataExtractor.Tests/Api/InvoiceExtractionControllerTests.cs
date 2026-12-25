using AI.StructuredDataExtractor.Api.Controllers;
using AI.StructuredDataExtractor.Application.Abstractions;
using AI.StructuredDataExtractor.Application.Models;
using AI.StructuredDataExtractor.Infrastructure.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace AI.StructuredDataExtractor.Tests.Api.Controllers;
public sealed class InvoiceExtractionControllerTests
{
    private readonly Mock<IInvoicePdfExtractionService> _pdfExtractionMock;
    private readonly InvoiceExtractionController _controller;

    public InvoiceExtractionControllerTests()
    {
        _pdfExtractionMock = new Mock<IInvoicePdfExtractionService>();

        var options = Options.Create(
            new AzureDocumentIntelligenceOptions
            {
                MaxUploadSizeBytes = 1024
            });

        _controller = new InvoiceExtractionController(
            _pdfExtractionMock.Object,
            options);
    }

    [Fact]
    public async Task ExtractPdfAsync_WhenFileIsEmpty_ReturnsBadRequest()
    {
        // Arrange
        var file = CreateFile([], "invoice.pdf");

        // Act
        var response = await _controller.ExtractPdfAsync(
            file,
            CancellationToken.None);

        // Assert
        Assert.IsType<BadRequestObjectResult>(response.Result);

        VerifyPdfServiceWasNotCalled();
    }

    [Fact]
    public async Task ExtractPdfAsync_WhenFileIsTooLarge_ReturnsPayloadTooLarge()
    {
        // Arrange
        byte[] oversizedContent = new byte[2048];

        var file = CreateFile(oversizedContent, "invoice.pdf");

        // Act
        var response = await _controller.ExtractPdfAsync(
            file,
            CancellationToken.None);

        // Assert
        var result = Assert.IsType<ObjectResult>(response.Result);

        Assert.Equal(
            StatusCodes.Status413PayloadTooLarge,
            result.StatusCode);

        VerifyPdfServiceWasNotCalled();
    }

    [Fact]
    public async Task ExtractPdfAsync_WhenExtensionIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        byte[] content = "%PDF-1.7"u8.ToArray();

        var file = CreateFile(content, "invoice.txt");

        // Act
        var response = await _controller.ExtractPdfAsync(
            file,
            CancellationToken.None);

        // Assert
        Assert.IsType<BadRequestObjectResult>(response.Result);

        VerifyPdfServiceWasNotCalled();
    }

    [Fact]
    public async Task ExtractPdfAsync_WhenPdfSignatureIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        byte[] content = "INVALID-PDF"u8.ToArray();

        var file = CreateFile(content, "invoice.pdf");

        // Act
        var response = await _controller.ExtractPdfAsync(
            file,
            CancellationToken.None);

        // Assert
        Assert.IsType<BadRequestObjectResult>(response.Result);

        VerifyPdfServiceWasNotCalled();
    }

    [Fact]
    public async Task ExtractPdfAsync_WhenPdfIsValid_ReturnsOkWithInvoice()
    {
        // Arrange
        byte[] content = "%PDF-1.7"u8.ToArray();

        var file = CreateFile(content, "invoice.pdf");

        var expectedInvoice = new InvoiceExtractionResult
        {
            InvoiceNumber = "FAC-2026-001",
            Supplier = "Microsoft France",
            TotalAmount = 1200m,
            Currency = "EUR"
        };

        _pdfExtractionMock
            .Setup(x => x.ExtractAsync(
                It.IsAny<byte[]>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedInvoice);

        // Act
        var response = await _controller.ExtractPdfAsync(
            file,
            CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            response.Result);

        var invoice = Assert.IsType<InvoiceExtractionResult>(
            okResult.Value);

        Assert.Same(expectedInvoice, invoice);

        _pdfExtractionMock.Verify(
            x => x.ExtractAsync(
                It.Is<byte[]>(bytes => bytes.SequenceEqual(content)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ExtractPdfAsync_PassesCancellationTokenToService()
    {
        // Arrange
        byte[] content = "%PDF-1.7"u8.ToArray();

        var file = CreateFile(content, "invoice.pdf");

        using var cancellationTokenSource =
            new CancellationTokenSource();

        var cancellationToken = cancellationTokenSource.Token;

        _pdfExtractionMock
            .Setup(x => x.ExtractAsync(
                It.IsAny<byte[]>(),
                cancellationToken))
            .ReturnsAsync(new InvoiceExtractionResult());

        // Act
        await _controller.ExtractPdfAsync(
            file,
            cancellationToken);

        // Assert
        _pdfExtractionMock.Verify(
            x => x.ExtractAsync(
                It.IsAny<byte[]>(),
                cancellationToken),
            Times.Once);
    }

    private static IFormFile CreateFile(byte[] content, string fileName)
    {
        var stream = new MemoryStream(content);
        return new FormFile(
            stream,
            0,
            content.Length,
            "file",
            fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = "application/pdf"
        };
    }

    private void VerifyPdfServiceWasNotCalled()
    {
        _pdfExtractionMock.Verify(
            x => x.ExtractAsync(
                It.IsAny<byte[]>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}