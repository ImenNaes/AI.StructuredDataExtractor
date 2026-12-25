using AI.StructuredDataExtractor.Application.Abstractions;
using AI.StructuredDataExtractor.Application.Models;
using AI.StructuredDataExtractor.Application.Services;
using Moq;
using Xunit;

namespace AI.StructuredDataExtractor.Tests.Application.Services;
public sealed class InvoicePdfExtractionServiceTests
{
    private readonly Mock<IInvoiceDocumentAnalyzer> _documentAnalyzerMock;
    private readonly InvoicePdfExtractionService _service;
    public InvoicePdfExtractionServiceTests()
    {
        _documentAnalyzerMock = new Mock<IInvoiceDocumentAnalyzer>();
        _service = new InvoicePdfExtractionService(_documentAnalyzerMock.Object);
    }

    [Fact]
    public async Task ExtractAsync_WhenDocumentIsNull_ThrowsArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.ExtractAsync(null!));

        _documentAnalyzerMock.Verify(
            x => x.AnalyzeAsync(
                It.IsAny<byte[]>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ExtractAsync_WhenDocumentIsEmpty_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ExtractAsync([]));

        _documentAnalyzerMock.Verify(
            x => x.AnalyzeAsync(
                It.IsAny<byte[]>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ExtractAsync_WhenDocumentIsValid_ReturnsExtractedInvoice()
    {
        // Arrange
        byte[] documentContent = [1, 2, 3, 4, 5];

        var expectedInvoice = new InvoiceExtractionResult
        {
            InvoiceNumber = "FAC-2026-001",
            Supplier = "Microsoft France",
            Customer = "ABC Consulting",
            InvoiceDate = "2026-12-15",
            Subtotal = 1000m,
            TaxAmount = 200m,
            TotalAmount = 1200m,
            Currency = "EUR"
        };

        _documentAnalyzerMock
            .Setup(x => x.AnalyzeAsync(
                documentContent,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedInvoice);

        // Act
        var result = await _service.ExtractAsync(documentContent);

        // Assert
        Assert.NotNull(result);
        Assert.Same(expectedInvoice, result);
        Assert.Equal("FAC-2026-001", result.InvoiceNumber);
        Assert.Equal(1200m, result.TotalAmount);

        _documentAnalyzerMock.Verify(
            x => x.AnalyzeAsync(
                documentContent,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ExtractAsync_PassesCancellationTokenToAnalyzer()
    {
        // Arrange
        byte[] documentContent = [1, 2, 3];

        using var cancellationTokenSource =
            new CancellationTokenSource();

        var cancellationToken = cancellationTokenSource.Token;

        var expectedInvoice = new InvoiceExtractionResult
        {
            InvoiceNumber = "FAC-2026-003"
        };

        _documentAnalyzerMock
            .Setup(x => x.AnalyzeAsync(
                documentContent,
                cancellationToken))
            .ReturnsAsync(expectedInvoice);

        // Act
        var result = await _service.ExtractAsync(
            documentContent,
            cancellationToken);

        // Assert
        Assert.Same(expectedInvoice, result);

        _documentAnalyzerMock.Verify(
            x => x.AnalyzeAsync(
                documentContent,
                cancellationToken),
            Times.Once);
    }

    [Theory]
    [InlineData("Subtotal")]
    [InlineData("TaxAmount")]
    [InlineData("TotalAmount")]
    public async Task ExtractAsync_WhenAmountIsNegative_ThrowsInvalidOperationException(
        string invalidField)
    {
        // Arrange
        byte[] documentContent = [1, 2, 3];

        var invoice = new InvoiceExtractionResult
        {
            Subtotal = invalidField == "Subtotal" ? -100m : 100m,
            TaxAmount = invalidField == "TaxAmount" ? -20m : 20m,
            TotalAmount = invalidField == "TotalAmount" ? -120m : 120m
        };

        _documentAnalyzerMock
            .Setup(x => x.AnalyzeAsync(
                It.IsAny<byte[]>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(invoice);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ExtractAsync(documentContent));
    }

    [Fact]
    public async Task ExtractAsync_WhenAmountsAreMissing_ReturnsResult()
    {
        // Arrange
        var invoice = new InvoiceExtractionResult
        {
            InvoiceNumber = "FAC-2026-002",
            TotalAmount = null,
            Subtotal = null,
            TaxAmount = null
        };

        _documentAnalyzerMock
            .Setup(x => x.AnalyzeAsync(
                It.IsAny<byte[]>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(invoice);

        // Act
        var result = await _service.ExtractAsync([1, 2, 3]);

        // Assert
        Assert.Null(result.TotalAmount);
        Assert.Null(result.Subtotal);
        Assert.Null(result.TaxAmount);
    }
}
