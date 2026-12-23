
# .NET Test Automation Framework

![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![C%23](https://img.shields.io/badge/C%23-Programming-239120)
![Playwright](https://img.shields.io/badge/Playwright-Web%20Automation-45BA4B)
![xUnit](https://img.shields.io/badge/xUnit-v3-blue)
![Tests](https://img.shields.io/badge/Tests-77%20Passed-brightgreen)
![License](https://img.shields.io/badge/License-MIT-yellow)

## Overview

A modular and extensible test automation framework built with C#, .NET, Playwright, and xUnit.

The framework is designed to provide a unified foundation for Web, API, and Mobile test automation, following software engineering principles, maintainability, scalability, and separation of concerns.

The current implementation focuses on Web automation, automated evidence management, execution reporting, and framework reliability.

## Key Features

- Modular and extensible architecture
- Page Object Model (POM)
- Page Factory
- Cross-browser testing
- Centralized configuration management
- Independent browser contexts
- Parallel execution support
- Configurable element highlighting
- Configurable interaction delays
- Screenshot capture
- Video recording on test failure
- Playwright tracing on test failure
- Configurable execution logging
- Automatic HTML execution reports
- Thread-safe evidence and result management
- Unit and integration tests

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 10 | Application platform |
| Playwright | Web test automation |
| xUnit v3 | Test execution and assertions |
| HTML, CSS, JavaScript | Execution reporting |
| JSON | Configuration management |
| Git | Version control |
| GitHub | Source code management |

## Architecture

The framework is organized into independent projects with clearly defined responsibilities.

```text
dotnet-test-automation-framework/
│
├── AutomationFramework.Core/
│   ├── Configuration/
│   ├── Evidence/
│   ├── Logging/
│   ├── Reporting/
│   ├── TestData/
│   └── Utilities/
│
├── AutomationFramework.Web/
│   ├── Browsers/
│   ├── Components/
│   ├── Factories/
│   ├── Helpers/
│   └── Pages/
│
├── AutomationFramework.Tests/
│   ├── Base/
│   ├── Factories/
│   ├── Infrastructure/
│   ├── Unit/
│   ├── Web/
│   └── appsettings.json
│
├── Artifacts/
├── docs/
│   └── images/
│       ├── execution-dashboard.png
│       ├── test-results.png
│       ├── execution-evidence.png
│       ├── failed-test-details.png
│       └── failure-diagnostic-artifacts.png
├── PlaywrightAutomationFramework.slnx
├── README.md
└── LICENSE
```

### AutomationFramework.Core

Contains reusable infrastructure independent of the Web automation layer.

Responsibilities include:

- Configuration management
- Evidence management
- Execution logging
- Test result management
- Reporting session management
- HTML report generation

### AutomationFramework.Web

Contains Web automation components implemented with Playwright.

Responsibilities include:

- Browser initialization
- Page Object Model
- Page Factory
- Element interactions
- Screenshot capture
- Video management
- Playwright tracing

### AutomationFramework.Tests

Contains automated test scenarios and framework validation tests.

Responsibilities include:

- Test lifecycle management
- Smoke tests
- Regression tests
- Unit tests
- Integration tests
- xUnit reporting integration

## Cross-Browser Testing

The framework supports the following browser engines:

| Browser | Status |
|---|---|
| Chromium | Supported |
| Firefox | Supported |
| WebKit | Supported |

The browser engine can be selected through the configuration file without modifying the test implementation.

## Configuration

The framework uses a centralized `appsettings.json` file.

```json
{
  "TestSettings": {
    "Environment": "QA",
    "WebBaseUrl": "https://playwright.dev/",
    "ApiBaseUrl": "",
    "Browser": "Chromium",
    "Headless": false,
    "DefaultTimeout": 30000,
    "NavigationTimeout": 60000,
    "CaptureScreenshot": true,
    "RecordVideoOnFailure": true,
    "EnableTracing": false,
    "HighlightElements": true,
    "InteractionDelay": 500,
    "EnableLogging": true,
    "MinimumLogLevel": "Info",
    "ArtifactsPath": "Artifacts"
  }
}
```

### Configuration Options

| Setting | Description |
|---|---|
| Environment | Target environment identifier |
| WebBaseUrl | Web application base URL |
| ApiBaseUrl | Reserved for future API automation |
| Browser | Chromium, Firefox, or WebKit |
| Headless | Enables headless browser execution |
| DefaultTimeout | Default operation timeout in milliseconds |
| NavigationTimeout | Navigation timeout in milliseconds |
| CaptureScreenshot | Enables screenshot capture |
| RecordVideoOnFailure | Retains recorded videos for failed tests |
| EnableTracing | Enables Playwright tracing |
| HighlightElements | Enables visual element highlighting |
| InteractionDelay | Interaction delay in milliseconds |
| EnableLogging | Enables execution logging |
| MinimumLogLevel | Minimum logging severity |
| ArtifactsPath | Execution artifacts directory |

## Evidence Management

Execution artifacts are organized by execution session and individual test.

```text
Artifacts/
└── ExecutionId/
    ├── Report.html
    ├── PassedTest/
    │   ├── Screenshots/
    │   │   └── 001_HomePage.png
    │   └── execution.log
    │
    └── FailedTest/
        ├── Screenshots/
        ├── Videos/
        │   └── execution.webm
        ├── Traces/
        │   └── trace.zip
        └── execution.log
```

The directory structure depends on the enabled configuration options and available evidence.

### Screenshots

Screenshots can be captured at relevant stages of test execution.

Evidence is organized using sequential file names to preserve the execution order.

### Video Recording

When enabled, browser sessions are recorded temporarily.

Videos are retained when a test fails during normal execution, reducing unnecessary storage consumption.

### Playwright Tracing

When enabled, Playwright traces are retained for failed tests during normal execution.

Traces provide additional diagnostic information, including:

- Browser interactions
- DOM snapshots
- Screenshots
- Network activity
- Execution timeline

### Logging

The framework provides configurable execution logging with four severity levels:

- Debug
- Info
- Warning
- Error

Logs assist with execution monitoring, troubleshooting, and failure analysis.

## HTML Execution Report

The framework automatically generates an HTML report at the end of a test execution session.

The report includes:

- Execution identification
- Start and end timestamps
- Execution duration
- Total number of tests
- Passed, failed, skipped, and unknown results
- Success rate
- Visual execution dashboard
- Test categories
- Browser and environment information
- Individual test duration
- Search and filtering by status, test type, and category
- Exception details and stack traces
- Screenshot visualization
- Embedded video playback
- Execution log links
- Playwright trace links

The report uses relative evidence paths, allowing the execution directory to be shared or archived while preserving its internal structure.

### Execution Dashboard

The dashboard below shows a validated local execution of 77 tests, with a 100% success rate and a total execution duration of 38.33 seconds.

![Execution Dashboard](docs/images/execution-dashboard.png)

### Test Results and Filtering

Interactive test results with search and filtering by status, test type, and category.

![Test Results](docs/images/test-results.png)

### Execution Evidence

Detailed test information with screenshots and execution logs, providing traceability even for successful tests.

![Execution Evidence](docs/images/execution-evidence.png)

### Failure Diagnostics

Detailed failure information, including exception type, error message, stack trace, source code location, and automatic failure screenshots when available.

The following example demonstrates an intentionally triggered assertion failure, separate from the successful 77-test execution shown above.

![Failed Test Details](docs/images/failed-test-details.png)

### Diagnostic Artifacts

Integrated video playback, execution logs, and Playwright trace files provide additional information for troubleshooting and root cause analysis when the corresponding evidence is enabled and available.

![Failure Diagnostic Artifacts](docs/images/failure-diagnostic-artifacts.png)

## Test Categories

| Category | Purpose |
|---|---|
| Smoke | Validation of critical functionality |
| Regression | Validation of existing application behavior |
| Unit | Validation of individual framework components |
| Integration | Validation of interactions between components |

## Framework Validation

The framework includes automated tests covering its own infrastructure and reporting capabilities.

| Test Group | Tests |
|---|---:|
| Configuration | 1 |
| Evidence Management | 11 |
| Logging | 4 |
| Reporting Infrastructure | 33 |
| Page Factory | 4 |
| Web Helpers | 4 |
| Web Application Scenarios | 2 |
| HTML Report Validation | 18 |
| **Total** | **77** |

Latest validated execution:

- Total tests: 77
- Passed: 77
- Failed: 0
- Success rate: 100%

These results represent the latest validated local execution, not a live CI status.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Git
- PowerShell
- Visual Studio or another compatible .NET IDE

### Clone the Repository

```bash
git clone https://github.com/rodrigo-n-pereira/dotnet-test-automation-framework.git
cd dotnet-test-automation-framework
```

### Restore Dependencies

```bash
dotnet restore
```

### Build the Solution

```bash
dotnet build
```

### Install Playwright Browsers

After building the solution, execute the following command using PowerShell:

```powershell
pwsh ./AutomationFramework.Tests/bin/Debug/net10.0/playwright.ps1 install
```

### Execute All Tests

```bash
dotnet test
```

### Execute Smoke Tests

```bash
dotnet test --filter "Category=Smoke"
```

### Execute Regression Tests

```bash
dotnet test --filter "Category=Regression"
```

### Execute Unit Tests

```bash
dotnet test --filter "Category=Unit"
```

### Execute Integration Tests

```bash
dotnet test --filter "Category=Integration"
```

Tests can also be executed directly through Visual Studio Test Explorer.

## Design Principles

The framework follows software engineering practices focused on:

- Separation of concerns
- Reusability
- Maintainability
- Extensibility
- Test isolation
- Configuration-driven execution
- Thread safety
- Automated diagnostics
- Evidence traceability

## Roadmap

### Phase 1 - Web Automation

- [x] Framework architecture
- [x] Configuration management
- [x] Cross-browser support
- [x] Page Object Model
- [x] Page Factory
- [x] Screenshot management
- [x] Video recording on failure
- [x] Element highlighting
- [x] Execution logging
- [x] Playwright tracing
- [x] Automated HTML reporting
- [x] Unit and integration tests

### Phase 2 - API Automation

- [ ] Playwright APIRequestContext integration
- [ ] REST API testing
- [ ] HTTP request and response validation
- [ ] Authentication management
- [ ] API evidence and reporting
- [ ] Schema validation

### Phase 3 - CI/CD

- [ ] GitHub Actions integration
- [ ] Automated test execution
- [ ] Test execution filters
- [ ] Report and evidence publishing
- [ ] Quality gates

### Phase 4 - Mobile Automation

- [ ] Appium integration
- [ ] Android automation
- [ ] Mobile Page Objects
- [ ] Mobile evidence management
- [ ] Unified execution reporting

### Phase 5 - AI-Powered Test Automation

- [ ] Intelligent failure analysis
- [ ] Automated diagnostic recommendations
- [ ] Failure classification
- [ ] AI-assisted locator maintenance
- [ ] Functional requirement analysis
- [ ] Controlled automated code correction
- [ ] Human review and approval mechanisms

## Author

**Rodrigo Pereira**

QA Automation Engineer | Software Quality Assurance

Focused on test automation architecture, software quality engineering, automated testing, and continuous improvement.

## License

This project is licensed under the MIT License.

See the [LICENSE](LICENSE) file for details.
