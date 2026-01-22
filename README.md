# Document Extractor - AI-Powered Data Extraction Demo

[![.NET](https://img.shields.io/badge/.NET-7.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Code Style](https://img.shields.io/badge/Code%20Style-StyleCop-blue)](https://github.com/DotNetAnalyzers/StyleCopAnalyzers)

A production-ready .NET Core application demonstrating AI-powered document extraction using **Clean Architecture** principles, SOLID design patterns, and best practices.

---

## 🎯 Overview

This project showcases how to build a robust, maintainable, and testable application that integrates with an external AI extraction API. It demonstrates:

- **Clean Architecture** with clear separation of concerns
- **SOLID principles** throughout the codebase
- **Async/await** patterns for all I/O operations
- **Dependency Injection** for loose coupling
- **Comprehensive error handling** and logging
- **Unit testing** with high code coverage
- **Beautiful console UI** using Spectre.Console
- **RESTful API** with Swagger documentation

---

## ✨ Features

### 🤖 AI-Powered Extraction

- Generate JSON schemas automatically from sample documents
- Extract structured data from documents using custom schemas
- Support for PDFs, images, and text files
- Async processing with webhook notifications

### 🎨 Beautiful Console Interface

- Interactive menu system
- Real-time progress indicators
- Formatted JSON output with syntax highlighting
- Table views for job history
- ASCII art branding

### 🔌 RESTful API

- HTTP endpoints for extraction operations
- Webhook receiver for async notifications
- Swagger/OpenAPI documentation
- Health check endpoints
- CORS support

### 🏗️ Production-Ready Architecture

- Clean Architecture (Core → Infrastructure → Application)
- Repository and Strategy patterns
- Comprehensive logging with Serilog
- Retry logic with Polly
- Configuration management
- Environment-based settings

---

## 📁 Project Structure

```
DocumentExtractor/
├── src/
│   ├── DocumentExtractor.Core/              # Domain Layer (no dependencies)
│   │   ├── Models/                          # Domain entities
│   │   ├── Interfaces/                      # Abstractions
│   │   └── Exceptions/                      # Custom exceptions
│   │
│   ├── DocumentExtractor.Infrastructure/    # Infrastructure Layer
│   │   ├── Services/                        # API integration
│   │   ├── Configuration/                   # Settings
│   │   └── Extensions/                      # DI registration
│   │
│   ├── DocumentExtractor.Console/           # Console Application
│   │   ├── Commands/                        # Command implementations
│   │   └── UI/                              # Console UI components
│   │
│   └── DocumentExtractor.Api/               # Web API
│       ├── Controllers/                     # API endpoints
│       ├── DTOs/                            # Data transfer objects
│       └── Middleware/                      # HTTP pipeline
│
├── tests/
│   ├── DocumentExtractor.Core.Tests/        # Unit tests
│   └── DocumentExtractor.Infrastructure.Tests/
│
├── .editorconfig                            # Code style rules
├── Directory.Build.props                    # Shared MSBuild properties
├── stylecop.json                            # StyleCop configuration
└── DocumentExtractor.sln                    # Solution file
```

---

## 🛠️ Tech Stack

| Category              | Technology                                            |
| --------------------- | ----------------------------------------------------- |
| **Framework**         | .NET 10, C# 11                                        |
| **Architecture**      | Clean Architecture, SOLID Principles                  |
| **HTTP Client**       | HttpClient with IHttpClientFactory                    |
| **Resilience**        | Polly (retry, circuit breaker, timeout)               |
| **Logging**           | Serilog (Console + File sinks)                        |
| **Console UI**        | Spectre.Console                                       |
| **API Framework**     | ASP.NET Core Minimal APIs                             |
| **API Documentation** | Swagger/OpenAPI                                       |
| **Testing**           | xUnit, Moq, FluentAssertions                          |
| **Code Quality**      | StyleCop, Roslyn Analyzers, SonarAnalyzer             |
| **Configuration**     | appsettings.json, User Secrets, Environment Variables |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- A running instance of the ZeroDocs Extraction API
- API credentials (client ID and secret)

### Installation

1. **Clone the repository**

   ```bash
   git clone <repository-url>
   cd DocumentExtractor
   ```

2. **Restore dependencies**

   ```bash
   dotnet restore
   ```

3. **Build the solution**

   ```bash
   dotnet build
   ```

4. **Run tests**
   ```bash
   dotnet test
   ```

### Configuration

#### Console Application

1. Navigate to the Console project:

   ```bash
   cd src/DocumentExtractor.Console
   ```

2. Edit `appsettings.json` or use User Secrets:

   ```bash
   dotnet user-secrets set "ExtractionApi:ApiKey" "your-api-key"
   dotnet user-secrets set "ExtractionApi:BaseUrl" "http://localhost:3000/api/v1/extraction"
   ```

3. Run the console app:
   ```bash
   dotnet run
   ```

#### Web API

1. Navigate to the API project:

   ```bash
   cd src/DocumentExtractor.Api
   ```

2. Configure settings in `appsettings.json`:

   ```json
   {
     "ExtractionApi": {
       "BaseUrl": "http://localhost:3000/api/v1/extraction",
       "ApiKey": "your-api-key",
       "TimeoutSeconds": 30
     }
   }
   ```

3. Run the API:

   ```bash
   dotnet run
   ```

4. Open Swagger UI: `https://localhost:5001/swagger`

---

## 📖 Usage Examples

### Console Application

```
╔══════════════════════════════════════╗
║   Document Extractor - Main Menu    ║
╚══════════════════════════════════════╝

1. Generate Schema from Document
2. Extract Data with Schema
3. View Job History
4. Configure API Settings
5. Exit

Select an option: _
```

### Programmatic Usage

```csharp
// Inject services via DI
public class MyService
{
    private readonly ISchemaGenerationService _schemaService;
    private readonly IExtractionService _extractionService;

    public MyService(
        ISchemaGenerationService schemaService,
        IExtractionService extractionService)
    {
        _schemaService = schemaService;
        _extractionService = extractionService;
    }

    public async Task ProcessDocumentAsync(string filePath)
    {
        // Generate schema
        var jobId = await _schemaService.SubmitSchemaGenerationJobAsync(
            filePath,
            webhookUrl: "https://your-webhook.com/callback");

        // Wait for completion
        var schema = await _schemaService.WaitForSchemaAsync(
            jobId,
            timeout: TimeSpan.FromMinutes(2));

        // Extract data
        var extractionJobId = await _extractionService.SubmitExtractionJobAsync(
            filePath,
            schema,
            webhookUrl: "https://your-webhook.com/callback");

        // Get results
        var job = await _extractionService.GetJobStatusAsync(extractionJobId);
        Console.WriteLine($"Extracted {job.Result.Count} fields");
    }
}
```

---

## 🏗️ Architecture

### Clean Architecture Layers

```
┌─────────────────────────────────────────┐
│         Presentation Layer              │
│  (Console App, Web API, Controllers)    │
└─────────────┬───────────────────────────┘
              │
┌─────────────▼───────────────────────────┐
│       Infrastructure Layer              │
│  (HTTP Client, Services, External APIs) │
└─────────────┬───────────────────────────┘
              │
┌─────────────▼───────────────────────────┐
│           Core Layer                    │
│   (Models, Interfaces, Business Logic)  │
│          (No Dependencies)              │
└─────────────────────────────────────────┘
```

### Dependency Flow

- **Core** has no dependencies
- **Infrastructure** depends on **Core**
- **Console** & **API** depend on **Core** and **Infrastructure**
- **Tests** depend on their respective layers

### Design Patterns

- **Repository Pattern**: Abstraction over data access
- **Dependency Injection**: Loose coupling and testability
- **Strategy Pattern**: Flexible algorithm selection
- **Factory Pattern**: Object creation logic
- **Options Pattern**: Configuration management

---

## ✅ Code Quality

### Analyzers & Linters

This project uses multiple code quality tools:

- **StyleCop.Analyzers**: C# style and consistency
- **Microsoft.CodeAnalysis.NetAnalyzers**: Built-in Roslyn analyzers
- **SonarAnalyzer.CSharp**: Advanced code quality & security
- **EditorConfig**: Cross-IDE code style enforcement

### Build Configuration

- Nullable reference types enabled
- Warnings as errors (in Release mode)
- XML documentation required for public APIs
- Code analysis on build

### Run Code Analysis

```bash
# Build with full analysis
dotnet build /p:TreatWarningsAsErrors=true

# Run tests with coverage
dotnet test /p:CollectCoverage=true
```

---

## 🧪 Testing

### Run All Tests

```bash
dotnet test
```

### Run with Code Coverage

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Test Structure

- **Unit Tests**: Core business logic
- **Integration Tests**: HTTP client and API integration
- **Mocking**: Using Moq for dependencies
- **Assertions**: FluentAssertions for readable tests

---

## 📊 Performance

- Async/await throughout for non-blocking I/O
- HttpClient reuse via IHttpClientFactory
- Retry policies with exponential backoff
- Configurable timeouts
- Connection pooling

---

## 🔒 Security

- API keys stored in User Secrets (development)
- Environment variables for production
- HTTPS enforced in API
- Input validation
- Webhook signature verification

---

## 👤 Author

**Nazar Ivchenko**  
Portfolio Project - Document Extractor
