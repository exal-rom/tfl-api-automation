
# Engineering Journey

## From Requirement Discovery to Release Readiness

**Rafael Ordonez**\
Senior Quality & Test Automation Engineer\
Electronics Engineer

TfL â€” Senior Test Analyst Technical Assessment\
8 December 2026

---

## 1. Introduction

This document describes the engineering process followed
during the development of the TfL API automation framework.

Rather than presenting only the final implementation,
it provides visibility into the reasoning, discoveries,
technical decisions, corrective actions and verification
activities that shaped the solution.

The underlying principle throughout this journey was:

> Before automating a test, understand what needs to be
> verified, why it matters and what constitutes reliable
> evidence of correctness.

---

## 2. Engineering Lifecycle

```mermaid
flowchart TD
    A[Assignment Analysis] --> B[Requirement Discovery]
    B --> C[Exploratory API Testing]
    C --> D[Verification Checkpoint Selection]
    D --> E[Framework Architecture]
    E --> F[Automation Implementation]
    F --> G[Execution and Analysis]
    G --> H{Expected Behaviour?}
    H -->|No| I[Root Cause Investigation]
    I --> J[Corrective Action]
    J --> G
    H -->|Yes| K[Regression Verification]
    K --> L[Security and Repository Review]
    L --> M[Continuous Integration]
    M --> N[Release Readiness]
```

The development process was iterative rather than strictly
linear.

Discoveries made during exploratory testing influenced
the implementation, while implementation incidents
occasionally required revisiting earlier assumptions.

---

## 3. Requirement Discovery

The assignment defined nine mandatory scenarios across
four functional domains:

- Authentication.
- User management.
- Product management.
- Cart management.

Although the required scenarios were explicitly defined,
several implementation and verification details required
further investigation.

Three sources of requirements were considered:

| Source | Contribution |
|---|---|
| Technical assignment | Mandatory business objectives |
| DummyJSON documentation | API endpoints and documented behaviour |
| Exploratory execution | Actual response structures and observed behaviour |

The assignment established what needed to be verified.

The API documentation established how the service was
intended to be used.

Exploratory testing established what the service actually
returned under the selected test conditions.

Observed behaviour was not automatically treated as
a formally specified requirement.

Where necessary, assumptions were identified and documented.

---

## 4. Exploratory Testing Before Automation

Postman was selected as the initial investigation tool.

This allowed the API to be understood independently of
the C# automation implementation.

The exploratory phase established:

- HTTP methods and endpoint structures.
- Authentication requirements.
- Request payloads.
- Response status codes.
- Nested JSON structures.
- Pagination behaviour.
- Reference data.
- Financial calculation behaviour.
- Simulated creation, update and deletion semantics.

### Exploratory Evidence

| Scenario | Postman Test Checks | Result |
|---|---:|---|
| TC01 - Authentication | 3 | PASS |
| TC02 - Authenticated identity | 4 | PASS |
| TC03 - Red-haired users | 5 | PASS |
| TC04 - User creation | 8 | PASS |
| TC05 - Product price | 5 | PASS |
| TC06 - Product pagination | 7 | PASS |
| TC07 - Product update | 9 | PASS |
| TC08 - Cart discounts | 12 | PASS |
| TC09 - Cart deletion | 10 | PASS |
| **Total** | **63** | **PASS** |

These figures represent Postman test blocks, some containing
multiple assertions.

Five additional reference requests supported the discovery
and validation of expected data.

The exploratory collection was used as an engineering
investigation tool rather than as the final deliverable.

---

## 5. Verification Checkpoint Selection

A successful HTTP response does not necessarily establish
that the requested business operation was performed correctly.

For example, a cart creation request returning HTTP 201
could still contain incorrect products, quantities,
prices, discounts or aggregate totals.

Verification checkpoints were therefore selected according
to the business objective of each scenario.

| Domain | Principal Verification Risks |
|---|---|
| Authentication | Incorrect identity or unusable authentication token |
| Users | Incorrect filtering, missing records or incomplete personal data |
| Products | Incorrect identity, price, pagination or unintended modification |
| Carts | Incorrect products, financial calculations or deletion metadata |

The number of assertions was not treated as a quality
objective in itself.

The objective was to establish meaningful evidence that
each mandatory requirement had been satisfied.

---

## 6. Authentication: From Token Acquisition to Identity

### Initial Discovery

The authentication endpoint was initially invoked using
GET rather than POST.

The service returned an error indicating that an access
token was required.

Investigation established that the incorrect HTTP method
had been selected.

After correcting the request to POST, authentication
succeeded.

### Engineering Lesson

Before investigating an apparent service failure,
verify the outgoing request.

This includes:

- HTTP method.
- Endpoint.
- Headers.
- Authentication configuration.
- Request payload.

An incorrect test request must not be misclassified as
an application defect.

### Token Lifecycle

The access token was initially captured dynamically
during Postman exploration.

For the C# implementation, token management was
restricted to scenario-local memory.

TC02 independently authenticates before requesting
the protected user information.

This avoids a dependency on TC01 having executed first.

TC01 establishes token presence and storage.
TC02 provides evidence that the returned token can
actually be used for an authenticated operation.

Token presence alone is not proof of token usability.

---

## 7. User Filtering: Establishing a Reference Oracle

The requirement to verify the number of users with red
hair presented a fundamental verification question:

How can the expected number be established without
simply trusting the filtered response?

### Reference Strategy

The complete user dataset was retrieved separately
from the filtering endpoint.

The expected matching records were calculated locally
using the hair colour attribute.

```mermaid
flowchart LR
    A[Complete User Dataset] --> B[Local Filtering]
    B --> C[Expected User IDs]
    D[API Filtering Endpoint] --> E[Actual User IDs]
    C --> F[Comparison]
    E --> F
```

During exploratory execution:

| Metric | Observed Value |
|---|---:|
| Total users | 208 |
| Users with red hair | 25 |

The C# implementation dynamically calculates the expected
matching identities instead of permanently hardcoding
the observed count of 25.

Verification includes:

- Completeness of the reference dataset.
- Expected matching count.
- Actual returned count.
- Hair colour of every returned user.
- Order-independent comparison of user IDs.

### Investigation and Corrective Action

During exploration, incorrect query parameter syntax,
a misspelled field name and inconsistent Postman variable
capitalisation produced misleading results.

An initial suspicion of incorrect API behaviour was
withdrawn after the outgoing requests were corrected.

The documented filtering syntax was subsequently used:

    /users/filter?key=hair.color&value=Red

### Engineering Lesson

The quality of the verification mechanism must itself
be established before drawing conclusions about the
system under test.

### Residual Risk

The reference and filtered endpoints share the same
underlying service.

This provides useful consistency verification but is
not equivalent to an independent database or external
source of truth.

The current implementation also assumes the filtered
results fit within the returned page.

---

## 8. User Creation: Structural Data Integrity

The user creation requirement explicitly included
personal details, hair characteristics and a full address.

Exploratory testing established the complete nested
address structure, including:

- Street address.
- City.
- State.
- State code.
- Postal code.
- Latitude and longitude.
- Country.

The automation verifies the returned personal attributes
and performs structural comparisons of the hair and
address objects against the submitted request.

This approach detects missing or modified nested fields
that could otherwise be overlooked by superficial
response validation.

A positive returned identifier is also verified.

However, because DummyJSON simulates creation without
persisting the record, this does not establish identifier
uniqueness or persistent database integrity.

---

## 9. Product Verification: Identity, Position and Integrity

### Product Search

The iPhone 13 Pro was identified through the search
endpoint and cross-checked using direct product retrieval.

The established baseline was:

| Attribute | Expected Value |
|---|---|
| Product ID | 123 |
| Title | iPhone 13 Pro |
| Price | 1099.99 |

The automation verifies the exact product identity
and price rather than assuming the first search result
is necessarily the required product.

### Pagination

The requirement specified retrieval of the fifteenth
product, with only that product present in the response.

The selected parameters were:

    skip=14&limit=1

A separate exploratory request retrieving the first
15 products established the expected fifteenth item.

| Attribute | Expected Value |
|---|---|
| Product ID | 15 |
| Title | Wooden Bathroom Sink With Mirror |
| Price | 799.99 |

Verification covers:

- Exactly one returned product.
- Pagination metadata.
- Expected product identity.
- Expected product title.
- Expected price.

The fifteenth position and product ID 15 happened to
correspond in the observed dataset.

The implementation does not assume that a product's
identifier universally represents its position.

The fixed expectation depends on the API's default
ordering and dataset remaining consistent.

### Product Update

The original representation of product ID 121 is
retrieved before submitting the update request.

PATCH was selected because the requirement concerned
modification of a single attribute.

The returned title is compared with the requested title.

Selected unrelated attributes are also verified:

- Price.
- Brand.
- Category.
- Stock.
- Discount percentage.

This establishes that the simulated update does not
unexpectedly modify those attributes.

The response contains fewer attributes than the original
GET representation. Their absence was not interpreted
as evidence that those attributes had been deleted.

---

## 10. Cart Discounts: Understanding the Business Requirement

The cart discount scenario required particular attention
because the assignment explicitly distinguished discount
percentage from monetary discount value.

The API returns individual product discount percentages
and aggregate monetary totals, but no single aggregate
discount percentage.

Two interpretations were identified.

### Interpretation A - Combined Individual Percentages

The arithmetic sum of the five individual product
discount percentages.

### Interpretation B - Effective Cart Discount

The percentage reduction in the total cart value.

    Effective Discount (%) =
        (Original Total - Discounted Total)
        / Original Total * 100

These interpretations are mathematically different.

Adding percentages associated with differently priced
products does not establish the effective percentage
saving across the complete cart.

### Selected Test Data

Five distinct products with different prices and
discount percentages were deliberately selected.

| Product | Price | Discount |
|---|---:|---:|
| Wooden Bathroom Sink With Mirror | 799.99 | 8.80% |
| iPhone 5s | 199.99 | 12.91% |
| iPhone 13 Pro | 1099.99 | 9.37% |
| Cricket Helmet | 44.99 | 9.64% |
| Rolex Submariner Watch | 13999.99 | 5.05% |

Each product was included with quantity one.

The substantial variation in product prices makes
the difference between the two percentage
interpretations particularly visible.

### Observed Results

| Metric | Value |
|---|---:|
| Original cart total | 16144.95 |
| Discounted cart total | 15235.00 |
| Monetary discount | 909.95 |
| Combined individual percentages | 45.77% |
| Effective cart discount | 5.64% |

Both interpretations were implemented to address
the ambiguity transparently.

In a commercial environment, the intended business
definition would be confirmed with the requirement
owner before establishing the final acceptance criteria.

---

## 11. Financial Calculation and Rounding Discovery

Exploratory execution revealed that the cart creation
endpoint rounded individual discounted prices to
whole monetary units.

For example:

    Original price:      799.99
    Discount percentage: 8.80%
    Calculated value:    729.59088
    Returned value:      730

The automation accounts for this observed behaviour
using decimal arithmetic and whole-unit rounding.

Expected prices and discounts are obtained from the
original product catalogue before cart creation.

The calculation therefore does not simply reproduce
the monetary totals returned by the operation being
verified.

```mermaid
flowchart TD
    A[Product Catalogue] --> B[Reference Prices and Discounts]
    B --> C[Independent Calculations]
    C --> D[Expected Line and Cart Totals]
    E[Cart Creation Request] --> F[Actual Cart Response]
    D --> G[Business Rule Verification]
    F --> G
```

### Additional API Observation

A difference was identified between cart creation
and existing-cart retrieval representations.

| Characteristic | Cart Creation | Cart Retrieval |
|---|---|---|
| Discounted line field | discountedPrice | discountedTotal |
| Observed precision | Whole units | Two decimal places |

This was recorded as a potential API contract
inconsistency rather than a confirmed defect.

Further investigation would be required to determine
whether the difference is intentional.

### Engineering Lesson

Observed financial behaviour must not automatically
be accepted as the correct business rule.

In a production financial system, rounding rules,
currency precision and calculation order should be
explicitly specified and independently verified.

---

## 12. Cart Deletion: Evidence Without Persistence

The original cart is retrieved before issuing DELETE.

The returned deletion representation is then verified
against the original cart.

Verification includes:

- Cart identity.
- Deletion indicator.
- Valid deletion timestamp.
- Plausibility of the deletion timestamp.
- Original user identity.
- Original products and quantities.
- Original monetary totals.

A two-minute tolerance is applied to timestamp
verification to accommodate potential clock differences.

DummyJSON documents deletion as a simulated operation.

A subsequent GET returning the original cart would
therefore not establish a deletion defect.

The test validates the documented operation rather
than imposing an unsupported persistence requirement.

---

## 13. Framework Architecture Decisions

The framework was deliberately kept proportionate
to the nine mandatory scenarios.

| Decision | Rationale |
|---|---|
| C# and .NET 10 | Required language and modern LTS platform |
| Playwright API | Dedicated HTTP request context |
| Reqnroll | Business-readable Gherkin requirements |
| NUnit | Test execution and assertions |
| Scenario-local state | Independence and reproducibility |
| Centralised configuration | Maintainability and environment flexibility |
| Lifecycle hooks | Consistent resource management |
| JSON-based validation | Direct verification of nested response structures |
| Decimal arithmetic | Appropriate precision for monetary calculations |

Strongly typed models were considered but not introduced
for every response structure.

For the scope of this assessment, structured JSON
validation provided a proportionate and maintainable
solution without introducing unnecessary abstraction.

No browser installation was required because the
framework exclusively exercises API endpoints.

---

## 14. Implementation Incidents and Corrective Actions

Engineering quality includes the ability to recognise,
investigate and correct problems within the test
framework itself.

### Incident 1 - Feature File Naming

During implementation, a feature file was inadvertently
renamed and another file was created with a comma
instead of a period in its extension.

This resulted in unexpected generated feature files
and incorrect feature discovery.

The filenames were corrected, stale generated files
were removed and test discovery was repeated.

**Lesson:** successful compilation does not establish
that every intended scenario has been discovered.

### Incident 2 - Step Definition State Ownership

During product update implementation, several product
step definitions were inadvertently placed within
the user step definition class.

Reqnroll discovered the bindings successfully, but
the response was stored in a different class instance
from the one performing the subsequent verification.

This resulted in a NullReferenceException.

The implementation was corrected by restoring
the product-specific methods and state to the
appropriate step definition class.

Regression execution confirmed the correction.

**Lesson:** successful binding discovery does not
guarantee correct scenario state management.

### Incident 3 - NUnit Diagnostic Output

An NUnit analyser warning was identified in the
diagnostic logging implementation.

The logging statement was corrected to use
TestContext.Out.WriteLine.

Subsequent execution confirmed successful compilation
and regression.

### Incident 4 - Duplicate Console Output

During execution with normal console logger verbosity,
duplicated diagnostic output was observed.

NUnit consistently reported the expected nine scenarios.

Execution using minimal verbosity did not reproduce
the duplicated console output.

No evidence established duplicate scenario execution.

The precise cause of the reporting behaviour was not
investigated further and remains a diagnostic limitation.

### Corrective Action Principle

Framework failures, test-data problems, configuration
errors and application defects must be distinguished.

A failing automated test is an investigation trigger,
not automatically proof of an application defect.

---

## 15. Regression and Release Verification

After implementation of all nine scenarios, the
template-generated sample test was removed.

This ensured the final execution count corresponded
exactly to the mandatory requirements.

The framework subsequently underwent:

1. Complete functional regression.
2. Configuration externalisation.
3. Authentication implementation refactoring.
4. Post-refactoring regression.
5. Release configuration compilation and execution.

### Final Local Release Evidence

| Metric | Result |
|---|---:|
| Mandatory scenarios discovered | 9 |
| Passed | 9 |
| Failed | 0 |
| Skipped | 0 |
| Reported test execution duration | 18 seconds |
| Test target duration | 26.2 seconds |
| Total build duration | 32.4 seconds |

All nine mandatory scenarios passed in the Release
configuration.

The different durations reflect the test runner,
test target and overall build measurements.

---

## 16. Security and Repository Readiness

Functional success was not considered sufficient
for public repository publication.

Additional verification activities included:

### Dependency Assessment

Direct and transitive NuGet dependencies were checked
for known vulnerabilities.

No vulnerable packages were reported by the configured
NuGet source on 8 December 2026.

### Repository Hygiene

The staged repository contents were inspected to
confirm that generated files, compiled binaries,
local configuration and execution artefacts were
not included.

### Staged Content Inspection

Security-related keyword searches were performed
against staged source content.

The reported matches were legitimate authentication,
configuration and exclusion-rule references.

No private credentials or actual access token values
were identified in the supplied search results.

### Git Integrity

Git whitespace validation completed without
reported errors.

### Security Limitations

These activities provide targeted, point-in-time
release evidence.

They do not constitute exhaustive secret detection,
penetration testing or comprehensive supply-chain
security verification.

Repository hygiene and source-content security are
separate quality dimensions.

---

## 17. Continuous Integration

The GitHub Actions workflow was introduced to
support repeatable execution independently of the
original development machine.

```mermaid
flowchart LR
    A[Source Control] --> B[Ubuntu Runner]
    B --> C[Restore]
    C --> D[Release Build]
    D --> E[Regression]
    E --> F[TRX Evidence]
```

The workflow separates dependency restoration,
compilation and test execution.

This provides clearer diagnostic boundaries when
an execution fails.

Additional decisions included:

- Read-only repository permissions.
- Ten-minute job timeout.
- Push, pull request and manual execution triggers.
- Machine-readable TRX test results.
- Fourteen-day artefact retention.
- Attempted evidence publication even after test failure.

The Ubuntu runner also provides an opportunity to
verify portability beyond the Windows development
environment.

Successful local execution does not establish
successful independent CI execution.

At the time of initial documentation, the workflow
had been implemented but remote execution remained
a release verification activity that has since been completed successfully.

---

## 18. Release Readiness and Residual Risks

| Quality Dimension | Status |
|---|---|
| Mandatory requirement coverage | Verified locally |
| Functional regression | Verified locally |
| Release configuration | Verified locally |
| Dependency vulnerability assessment | Completed |
| Repository hygiene | Completed |
| Targeted security inspection | Completed |
| Independent CI execution | PASS - 9/9 |

Remaining risks include:

- Availability of the external DummyJSON service.
- Changes to the public reference dataset.
- Fixed identity and product baseline expectations.
- Shared underlying service for reference verification.
- Filtering pagination assumptions.
- Unconfirmed financial rounding requirements.
- Simulated rather than persistent write operations.
- Limited negative and non-functional coverage.

These limitations are documented rather than concealed
behind successful execution results.

Further test coverage should be driven by business
risk, contractual requirements and operational impact.

---

## 19. Human Engineering and AI Collaboration

ChatGPT was used throughout the development journey.

Its contribution included:

- Requirement interpretation and discussion.
- Technical explanations.
- Framework architecture suggestions.
- Substantial automation code generation.
- Gherkin scenario drafting.
- Troubleshooting and corrective suggestions.
- CI workflow generation.
- Documentation drafting.

My contribution included active participation in
requirement analysis, exploratory API execution,
verification checkpoint selection, implementation
decisions, local framework execution and investigation
of unexpected results.

The resulting framework was repeatedly executed
and verified rather than accepted solely on the
basis of AI-generated recommendations.

Several implementation incidents reinforced the
importance of empirical verification and human
engineering judgement.

AI assistance accelerated development but did not
remove the need to understand the requirements,
evaluate the proposed solution or verify its behaviour.

The responsibility for the submitted engineering
work remains with me.

---

## 20. Conclusion

The principal outcome of this assessment is not
simply a framework containing nine passing tests.

It is a demonstrable engineering process connecting
requirements, exploratory discovery, meaningful
verification, automation implementation, corrective
actions and release preparation.

The journey reinforced several principles:

- Understand before automating.
- Verify the verification mechanism.
- Establish expected outcomes independently where possible.
- Distinguish observations from formal requirements.
- Investigate failures before assigning responsibility.
- Preserve scenario independence.
- Document assumptions and residual risks.
- Validate AI-generated engineering output empirically.

A successful automated regression is an important
quality indicator.

Its value ultimately depends on the relevance,
accuracy and reliability of the verification
checkpoints that produced it.

---

**Rafael Ordonez**

Senior Quality & Test Automation Engineer\
Electronics Engineer

*Quality Engineering | Automation Architecture | API & Integration Testing*

December 2026

---

## Final Independent CI Verification

**Verification date:** 8 December 2026

**Verified implementation commit:** `97b2f98`

| Quality checkpoint | Result |
|---|---|
| Execution environment | GitHub Actions - Ubuntu Linux |
| Mandatory scenarios | 9/9 passed |
| Failed scenarios | 0 |
| Skipped scenarios | 0 |
| Test execution duration | 8.4179 seconds |
| Total pipeline duration | 40 seconds |
| TRX report generation | PASS |
| Artefact publication | PASS |
| Artefact size | 4,269 bytes |

The initial CI execution passed all nine scenarios but exposed
deprecation warnings associated with GitHub Actions dependencies.

Corrective maintenance upgraded the following actions:

- actions/checkout: v4 to v6
- actions/setup-dotnet: v4 to v5
- actions/upload-artifact: v4 to v6

The subsequent independent regression passed all nine scenarios
without functional changes to the C# framework.

The previously observed deprecation warnings were absent from
the reviewed execution evidence.

### Verification evidence

- [Successful CI execution](https://github.com/exal-rom/tfl-api-automation/actions/runs/48146879878)
- [TRX execution artefact](https://github.com/exal-rom/tfl-api-automation/actions/runs/48146879878/artifacts/16207783681)

Artefact availability is subject to the configured 14-day retention period.

**Technical release decision: PASS.**
