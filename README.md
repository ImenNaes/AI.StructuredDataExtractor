# AI Structured Data Extractor

**Invoice PDF Extraction API | .NET 10 | C# | Azure AI Document Intelligence | Azure DevOps**

AI Structured Data Extractor is an ASP.NET Core Web API that extracts structured information from invoice PDF documents using Azure AI Document Intelligence.

The API accepts a PDF file, validates it, analyzes its contents using the `prebuilt-invoice` model, and returns the extracted invoice details as JSON.

The project focuses on clean separation of responsibilities, Azure integration, automated testing, error handling, and CI/CD.

## Features

- Upload invoice PDF files through a REST API.
- Extract invoice numbers, suppliers, customers, dates, amounts, taxes, and currencies.
- Return a strongly typed `InvoiceExtractionResult`.
- Validate uploaded file type, content, and size.
- Handle documents without recognizable invoice information.
- Centralize exception handling using ASP.NET Core `IExceptionHandler`.
- Test endpoints through Swagger UI.
- Run automated tests with xUnit and Moq.
- Build and deploy through Azure DevOps Pipelines.
- Store application secrets securely in Azure Key Vault.

## Technologies

| Category | Technology |
|---|---|
| Backend | ASP.NET Core Web API, .NET 10, C# |
| Document processing | Azure AI Document Intelligence |
| Hosting | Azure App Service (Linux) |
| Configuration | Azure Key Vault |
| Authentication | Microsoft Entra ID, Managed Identity |
| CI/CD | Azure DevOps Pipelines |
| Source control | GitHub |
| API documentation | OpenAPI, Swagger UI |
| Testing | xUnit, Moq |

## Architecture

The solution is organized into four projects:

```text
AI.StructuredDataExtractor/
├── AI.StructuredDataExtractor/
│   ├── Controllers/
│   ├── ExceptionHandling/
│   ├── Program.cs
│   └── appsettings.json
├── AI.StructuredDataExtractor.Application/
│   ├── Abstractions/
│   ├── Exceptions/
│   ├── Models/
│   └── Services/
├── AI.StructuredDataExtractor.Infrastructure/
│   ├── Configuration/
│   ├── DocumentIntelligence/
│   └── DependencyInjection.cs
├── AI.StructuredDataExtractor.Tests/
├── docs/
│   ├── Invoices/
│   │   └── sample-invoice.pdf
│   └── screenshots/
│       ├── 01-swagger-endpoint.png
│       ├── 02-extraction-success.png
│       ├── 03-no-invoice-data.png
│       ├── 04-invalid-file.png
│       ├── 05-unit-tests.png
│       ├── 06-azure-pipeline.png
│       ├── 07-azure-app-service.png
│       ├── 08-document-intelligence.png
│       └── 09-azure-key-vault.png
├── azure-pipelines.yml
├── AI.StructuredDataExtractor.slnx
└── README.md
```

### Responsibilities

- **API:** Handles HTTP requests, PDF uploads, input validation, and HTTP responses.
- **Application:** Coordinates invoice extraction and applies business validation.
- **Infrastructure:** Integrates with Azure AI Document Intelligence and manages external service configuration.
- **Tests:** Verifies application behavior using automated tests.

## How It Works

1. A client uploads a PDF through Swagger UI or another HTTP client.
2. The API checks the file extension, size, and PDF signature.
3. `InvoicePdfExtractionService` coordinates the processing.
4. `AzureInvoiceDocumentAnalyzer` sends the PDF to Azure AI Document Intelligence.
5. The `prebuilt-invoice` model identifies invoice fields.
6. The extracted values are mapped to `InvoiceExtractionResult`.
7. The API returns the structured JSON response.

No database is required. Extracted data is returned directly to the client.

## API Endpoint

### Extract Invoice from PDF

`POST /api/invoice-extraction/extract-pdf`

**Content-Type:** `multipart/form-data`

| Parameter | Type | Description |
|---|---|---|
| `file` | PDF file | Invoice document to analyze |

### Sample Invoice

A sample invoice is included to reproduce the extraction scenario.

docs/Invoices/sample-invoice.pdf

### Swagger Upload

docs/screenshots/01-swagger-endpoint.png

### Example JSON Response

```json
{
  "invoiceNumber": "FAC-2026-0042",
  "supplier": "Atelier Demo SAS",
  "customer": "Entreprise Test SARL",
  "invoiceDate": "2026-12-15",
  "subtotal": 800.00,
  "taxAmount": 160.00,
  "totalAmount": 960.00,
  "currency": "EUR"
}
```

The values above correspond to the example invoice used for testing.

### Extraction Result in Swagger

docs/screenshots/02-extraction-success.png

## Validation and Error Handling

The API validates uploaded files before sending them to Azure Document Intelligence.

It also uses a centralized exception handler to return consistent error responses for business and technical failures.

### Supported Scenarios

| Scenario | Expected HTTP status |
|---|---|
| Valid invoice PDF | `200 OK` |
| Missing or empty file | `400 Bad Request` |
| Unsupported file type or invalid PDF signature | `400 Bad Request` |
| File exceeding configured size limit | `413 Payload Too Large` |
| PDF without recognizable invoice data | `422 Unprocessable Entity` |
| Unexpected processing failure | `500 Internal Server Error` |

### PDF Without Invoice Data

A PDF can be technically valid without containing invoice information, such as a technical document or an article.

When no recognizable invoice fields are extracted, the application raises `InvoiceDataNotFoundException`, which is handled centrally.

Example response:

```json
{
  "title": "Document non exploitable",
  "status": 422,
  "detail": "Aucune donnée de facture identifiable dans le document PDF.",
  "instance": "/api/invoice-extraction/extract-pdf"
}
```
docs/screenshots/03-no-invoice-data.png

### Invalid File

The API rejects empty files, unsupported extensions, and files without a valid PDF signature.

docs/screenshots/04-invalid-file.png

## Automated Testing

The project uses **xUnit** and **Moq** to test application behavior independently of Azure services.

Tests cover:

- Null or empty document input.
- Successful invoice extraction.
- Passing cancellation tokens to the document analyzer.
- Documents without recognizable invoice data.
- Missing invoice amounts.
- Negative amount validation.

The document analyzer is mocked in application unit tests, so these tests do not require live Azure calls.

Run the tests with:

```bash
dotnet test AI.StructuredDataExtractor.slnx --configuration Release
```

### Test Results

docs/screenshots/05-unit-tests.png

## CI/CD with Azure DevOps

The repository includes an `azure-pipelines.yml` file that automates building, testing, publishing, and deploying the application.

### Continuous Integration

1. Install the .NET 10 SDK.
2. Restore NuGet dependencies.
3. Build the solution in Release mode.
4. Execute automated tests.
5. Publish the API.
6. Generate the deployment artifact.

### Continuous Deployment

1. Retrieve the published artifact.
2. Authenticate using an Azure service connection.
3. Deploy the API to Azure App Service for Linux.

The pipeline is configured to run on updates to the `main` branch.

### Pipeline Execution

docs/screenshots/06-azure-pipeline.png

## Azure Infrastructure

The application uses Azure services for document processing, hosting, and secure configuration.

| Azure Service | Responsibility |
|---|---|
| Azure App Service | Hosts the ASP.NET Core API |
| Azure AI Document Intelligence | Analyzes invoice PDFs |
| Azure Key Vault | Stores application secrets and configuration values |
| Microsoft Entra ID | Provides identity-based access to Azure resources |
| Azure Resource Group | Organizes project resources |

### Azure App Service

The API is deployed to an Azure App Service running .NET 10 on Linux.

docs/screenshots/07-azure-app-service.png

### Azure AI Document Intelligence

The application uses the `prebuilt-invoice` model to identify invoice information, including invoice identifiers, supplier and customer names, dates, and financial amounts.

docs/screenshots/08-document-intelligence.png

### Azure Key Vault

Azure Key Vault centralizes sensitive configuration values, keeping API keys and service credentials out of the source code.

The deployed application uses its managed identity to access the required secrets.

docs/screenshots/09-azure-key-vault.png

## Running Locally

### Prerequisites

- .NET 10 SDK
- Visual Studio or another .NET-compatible development environment
- Access to an Azure AI Document Intelligence resource
- Required Azure configuration and credentials

### Clone the Repository

```bash
git clone https://github.com/ImenNaes/AI.StructuredDataExtractor.git
cd AI.StructuredDataExtractor
```

### Restore and Build

```bash
dotnet restore AI.StructuredDataExtractor.slnx
dotnet build AI.StructuredDataExtractor.slnx --configuration Release
```

### Run Tests

```bash
dotnet test AI.StructuredDataExtractor.slnx --configuration Release
```

### Start the API

```bash
dotnet run --project AI.StructuredDataExtractor/AI.StructuredDataExtractor.Api.csproj
```

Open the Swagger UI at the local address and port displayed by the application.

### Configuration

The application requires Azure Document Intelligence configuration, including:

- Service endpoint
- API key
- Invoice model identifier
- Maximum upload size

For Azure deployments, secrets are loaded from Azure Key Vault.

Do not commit API keys, credentials, or other sensitive configuration values to GitHub.

## Future Improvements

- Angular frontend for uploading and reviewing invoices.
- Optional database persistence for extracted results.
- Additional invoice consistency checks.
- Extended integration tests.
- Improved monitoring and operational diagnostics.

## Project Purpose

AI Structured Data Extractor demonstrates the development of a document-processing REST API using .NET and Azure AI services.

The project emphasizes maintainable code, clear service boundaries, business validation, automated testing, secure cloud configuration, and CI/CD.

It is intended as a practical portfolio project demonstrating the integration of Azure AI capabilities into a modern .NET application.
