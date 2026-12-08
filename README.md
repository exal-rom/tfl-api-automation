
# TfL | API Test Automation Framework

[![TfL API Automation Tests](https://github.com/exal-rom/tfl-api-automation/actions/workflows/api-tests.yml/badge.svg?branch=main)](https://github.com/exal-rom/tfl-api-automation/actions/workflows/api-tests.yml)

### From Requirement Discovery to Release Readiness

**Rafael Ordonez**\
Senior Quality & Test Automation Engineer\
Electronics Engineer | Quality Engineering | Test Architecture

Technical Assessment â€” Senior Test Analyst\
8 December 2026

---

![C#](https://img.shields.io/badge/Language-C%23-512BD4)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![Playwright](https://img.shields.io/badge/Playwright-API-2EAD33)
![Reqnroll](https://img.shields.io/badge/BDD-Reqnroll-blue)
![NUnit](https://img.shields.io/badge/Runner-NUnit-green)
![Tests](https://img.shields.io/badge/Local%20Regression-9%2F9%20Passed-brightgreen)

---

## Executive Summary

A production-oriented API test automation framework developed
in response to the Transport for London Senior Test Analyst
technical assessment.

The framework combines exploratory API testing, behaviour-driven
development, business-rule verification, independent reference
data validation and continuous integration.

The objective extends beyond demonstrating successful HTTP
requests. It is to establish meaningful evidence that the
system behaves in accordance with its requirements.

> A passing automated test is only as valuable as the
> verification checkpoints it contains.

## Quality at a Glance

| Quality Indicator | Result |
|---|---:|
| Mandatory requirements covered | 100% |
| Automated Gherkin scenarios | 9 |
| Successful automated scenarios | 9/9 |
| Postman exploratory test checks | 63/63 |
| Failed scenarios | 0 |
| Skipped scenarios | 0 |
| Compilation warnings reported | 0 |
| Known vulnerable dependencies reported | 0 |
| Debug regression | PASS |
| Release regression | PASS |
| GitHub Actions | PASS - 9/9 scenarios |

Local verification completed on 8 December 2026.

Dependency security results reflect the configured NuGet
advisory sources at the time of assessment.

---

## 1. Engineering Philosophy

Automation is not the starting point of quality engineering.

Before implementing the framework, the API was explored using
Postman to establish its behaviour, understand its data
structures, identify meaningful verification checkpoints and
resolve ambiguities within the assignment.

The engineering approach followed five principles:

1. Understand the requirement before implementing the test.
2. Establish expected behaviour independently of the response
   being verified, wherever practical.
3. Validate business outcomes, not merely HTTP status codes.
4. Maintain scenario independence and reproducibility.
5. Treat release readiness as a broader quality objective
   than functional test success.

The complete development process, including discoveries,
corrective actions and engineering decisions, is documented in:

[Engineering Journey â€” From Requirement Discovery to Release Readiness](docs/ENGINEERING_JOURNEY.md)

---

## 2. Technology Stack

| Technology | Responsibility |
|---|---|
| C# | Automation implementation |
| .NET 10 | Runtime and development platform |
| Microsoft Playwright | API request execution |
| Reqnroll | Behaviour-driven development |
| Gherkin | Business-readable requirements |
| NUnit | Test execution and assertions |
| System.Text.Json | Structured JSON validation |
| Postman | Exploratory testing and verification discovery |
| Git | Version control |
| GitHub Actions | Continuous integration |
| TRX | Machine-readable execution evidence |

### Why Playwright?

Playwright provides a dedicated API request context that
supports REST API interaction independently of browser
automation.

This enables the framework to benefit from Playwright's
request management capabilities without introducing
unnecessary browser dependencies.

---

## 3. Framework Architecture

```mermaid
flowchart TD
    A[Business Requirements] --> B[Gherkin Features]
    B --> C[Reqnroll Step Definitions]
    C --> D[Playwright API Client]
    E[Centralised Configuration] --> D
    F[Scenario Lifecycle Hooks] --> D
    D --> G[DummyJSON REST API]
    G --> H[Response and Business Rule Verification]
    H --> I[NUnit Execution Results]
    I --> J[TRX Evidence]
    K[GitHub Actions] --> B
```

The architecture separates business requirements,
automation implementation, API connectivity, configuration
and resource lifecycle management.

Each scenario receives its own API request context,
initialised before execution and disposed afterwards.

Authentication tokens are maintained in scenario-local
memory, avoiding dependencies between scenarios.

### Repository Structure

```text
TfL-API-Automation/
|
+-- .github/
|   +-- workflows/
|       +-- api-tests.yml
|
+-- docs/
|   +-- ENGINEERING_JOURNEY.md
|
+-- TfL.Api.Tests/
|   +-- Clients/
|   |   +-- DummyJsonClient.cs
|   +-- Configuration/
|   |   +-- TestConfiguration.cs
|   +-- Features/
|   |   +-- Authentication.feature
|   |   +-- Users.feature
|   |   +-- Products.feature
|   |   +-- Carts.feature
|   +-- Hooks/
|   |   +-- ScenarioHooks.cs
|   +-- StepDefinitions/
|   |   +-- AuthenticationSteps.cs
|   |   +-- UserSteps.cs
|   |   +-- ProductSteps.cs
|   |   +-- CartSteps.cs
|   +-- TfL.Api.Tests.csproj
|
+-- .gitignore
+-- README.md
```

---

## 4. Requirements Traceability

| ID | Functional Domain | Verification Objective | Local Result |
|---|---|---|---|
| TC01 | Authentication | Authenticate and store access token | PASS |
| TC02 | Authentication | Validate authenticated user identity | PASS |
| TC03 | Users | Validate users with red hair | PASS |
| TC04 | Users | Create user with complete nested address | PASS |
| TC05 | Products | Validate iPhone 13 Pro price | PASS |
| TC06 | Products | Retrieve the fifteenth product using pagination | PASS |
| TC07 | Products | Update product title and verify data integrity | PASS |
| TC08 | Carts | Create cart and validate discount percentages | PASS |
| TC09 | Carts | Delete cart and validate deletion response | PASS |

All nine mandatory scenarios are implemented using Gherkin.

### Functional Coverage

```mermaid
pie showData
    title Mandatory Scenario Distribution
    "Authentication" : 2
    "Users" : 2
    "Products" : 3
    "Carts" : 2
```

---

## 5. Beyond HTTP Status Codes

The verification strategy extends beyond successful
request execution.

### Authentication

- Access token presence and storage.
- Independent authentication for protected requests.
- Authenticated user identity verification.

### Users

- Complete reference dataset retrieval.
- Dynamic calculation of expected matching users.
- Order-independent comparison of user identities.
- Nested personal, hair and address data verification.

### Products

- Exact product identity and price verification.
- Pagination boundaries and response cardinality.
- Comparison of original and updated product attributes.

### Carts

- Catalogue-based reference prices and discounts.
- Independent monetary calculations.
- Individual and aggregate cart verification.
- Combined and effective discount percentages.
- Deletion metadata and original data integrity.

---

## 6. Business Rule Verification: Cart Discounts

The cart discount requirement presented an interesting
interpretation challenge.

The assignment explicitly requested discount percentage
verification rather than monetary discount verification.

The API returns individual product discount percentages
but does not provide a single aggregate cart percentage.

Two interpretations were therefore implemented.

| Verification Metric | Observed Result |
|---|---:|
| Original cart value | 16,144.95 |
| Discounted cart value | 15,235.00 |
| Monetary saving | 909.95 |
| Combined individual discount percentages | 45.77% |
| Effective cart discount percentage | 5.64% |

The effective cart discount is calculated as:

```text
(Original Total - Discounted Total)
---------------------------------- x 100
          Original Total
```

The expected values are calculated using prices and discounts
retrieved from the original catalogue endpoints rather than
relying exclusively on the cart creation response.

Monetary calculations use the C# decimal data type.

The implementation also accounts for the whole-unit rounding
behaviour observed during exploratory cart creation testing.

This is treated as observed API behaviour, not as a universal
financial rounding convention.

---

## 7. Getting Started

### Prerequisites

- .NET 10 SDK
- Git
- Internet connectivity
- Visual Studio or Visual Studio Code (optional)

Development SDK version: 10.0.404.

No browser installation is required.

### Restore Dependencies

```bash
dotnet restore TfL.Api.Tests/TfL.Api.Tests.csproj
```

### Execute the Complete Regression

```bash
dotnet test TfL.Api.Tests/TfL.Api.Tests.csproj
```

### Execute the Release Configuration

```bash
dotnet test TfL.Api.Tests/TfL.Api.Tests.csproj --configuration Release
```

### Execute an Individual Scenario

```bash
dotnet test TfL.Api.Tests/TfL.Api.Tests.csproj --filter "TestCategory=TC08"
```

### Execute a Functional Domain

```bash
dotnet test TfL.Api.Tests/TfL.Api.Tests.csproj --filter "TestCategory=products"
```

Available categories:

- authentication
- users
- products
- carts

### Generate Execution Evidence

```bash
dotnet test TfL.Api.Tests/TfL.Api.Tests.csproj --logger "trx;LogFileName=api-tests.trx" --results-directory TestResults
```

---

## 8. Configuration Management

Environment configuration is centralised in
`TestConfiguration.cs`.

| Environment Variable | Default |
|---|---|
| DUMMYJSON_BASE_URL | https://dummyjson.com |
| DUMMYJSON_USERNAME | emilys |
| DUMMYJSON_PASSWORD | emilyspass |

The default credentials are publicly available DummyJSON
demonstration credentials.

They are intentionally retained to allow reviewers to execute
the framework without additional configuration.

Private credentials must never be committed.

Alternative credentials must correspond to the identity
expectations defined in the authentication feature.

Additional configuration:

- API request timeout: 30 seconds.
- Authentication token expiry: 30 minutes.

---

## 9. Continuous Integration

```mermaid
flowchart LR
    A[Push / PR / Manual] --> B[Checkout]
    B --> C[Setup .NET 10]
    C --> D[Restore]
    D --> E[Release Build]
    E --> F[API Regression]
    F --> G[TRX Evidence]
```

The GitHub Actions workflow provides:

- Automated execution on pushes and pull requests.
- Manual execution for reviewers.
- An Ubuntu-based execution environment.
- Release configuration compilation.
- Complete regression execution.
- Machine-readable test evidence.
- Fourteen-day artefact retention.
- Read-only repository permissions.
- A ten-minute execution timeout.

The publication of execution evidence is attempted even
when test execution fails.

Independent cloud execution is a separate release
verification activity from successful local execution.

---

## 10. Security and Release Quality Gates

Release readiness was assessed across several quality
dimensions.

| Quality Gate | Status |
|---|---|
| Functional requirements coverage | PASS |
| Clean regression | PASS |
| Post-refactoring regression | PASS |
| Release configuration regression | PASS |
| Dependency vulnerability assessment | PASS |
| Repository hygiene | PASS |
| Git whitespace validation | PASS |
| Targeted staged-content security inspection | PASS |
| Independent GitHub Actions execution | PASS - 9/9 |

Direct and transitive NuGet dependencies were assessed using:

```bash
dotnet list TfL.Api.Tests/TfL.Api.Tests.csproj package --vulnerable --include-transitive
```

No known vulnerable packages were reported by the configured
NuGet source on 8 December 2026.

Authentication tokens are retained in memory and are not
deliberately included in logs or persisted to files.

Generated files, compiled binaries, local environment files,
private keys and execution artefacts are excluded from
version control.

These checks provide point-in-time release evidence rather
than an exhaustive security audit.

---

## 11. Assumptions and Residual Risks

### Simulated API Behaviour

DummyJSON simulates creation, update and deletion operations
without permanently modifying its underlying dataset.

The framework therefore validates returned representations
rather than incorrectly expecting persistent changes.

### External Dependencies

Execution depends on DummyJSON availability and the stability
of its public dataset.

### Reference Data

Separate API endpoints provide useful consistency checks,
although they share the same underlying service.

Certain identity and product expectations use fixed baseline
values established during exploratory testing.

### Pagination

The red-hair filtering scenario assumes the matching results
fit within the returned page.

### Financial Calculations

Cart rounding reflects observed API behaviour rather than
an independently specified financial contract.

### Execution Diagnostics

Duplicate console output was observed with normal logger
verbosity but not with minimal verbosity.

The test runner consistently reported nine executed scenarios.
The precise cause of the duplicated output was not established.

### Scope

Negative testing, comprehensive contract validation,
performance testing and penetration testing are outside the
mandatory assessment scope.

Further coverage should be prioritised according to business
risk rather than introduced solely to increase test counts.

---

## 12. Engineering Journey

The accompanying engineering journey provides transparency
into the complete development process:

- Requirement interpretation.
- Exploratory testing.
- Verification checkpoint selection.
- Framework architecture.
- Implementation decisions.
- Unexpected API behaviour.
- Root-cause analysis and corrective actions.
- Regression evidence.
- Security and release readiness.
- Continuous integration.
- Residual risks.

[Read the Engineering Journey](docs/ENGINEERING_JOURNEY.md)

---

## 13. AI Assistance and Engineering Accountability

Generative AI, specifically ChatGPT, was used during the
development of this assessment.

AI assistance included requirement interpretation,
architecture suggestions, substantial C# code generation,
Gherkin drafting, troubleshooting, CI workflow generation
and documentation.

I actively participated in the engineering decisions,
exploratory testing, implementation, execution and review
of the resulting framework.

The proposed verification checkpoints were evaluated
against the assignment requirements and observed API
behaviour.

The implementation was validated through practical
execution, corrective actions and repeated regression
testing.

AI-generated output was treated as engineering input
requiring human review and empirical verification,
not as evidence of correctness by itself.

---

## 14. References

- [DummyJSON API](https://dummyjson.com/docs)
- [Playwright for .NET](https://playwright.dev/dotnet/)
- [Reqnroll](https://docs.reqnroll.net/)
- [NUnit](https://docs.nunit.org/)
- [.NET](https://learn.microsoft.com/dotnet/)
- [GitHub Actions](https://docs.github.com/actions)

---

## Conclusion

This framework demonstrates a structured quality engineering
approach encompassing requirement discovery, exploratory
testing, business-rule validation, maintainable automation,
regression verification and release preparation.

The emphasis throughout development has been on the relevance
and reliability of verification, rather than the number of
automated tests alone.

---

**Rafael Ordonez**

Senior Quality & Test Automation Engineer\
Electronics Engineer

*Quality Engineering | Automation Architecture | API & Integration Testing*

December 2026

---

*Quality is not measured solely by the number of passing tests,
but by the confidence those tests provide in the system
under verification.*
