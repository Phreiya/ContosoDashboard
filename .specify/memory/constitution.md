<!--
SYNC IMPACT REPORT
Version change: 0.0.0 -> 1.0.0
Modified principles: none (initial constitution from placeholder scaffold)
Added sections: Core Principles, Additional Constraints, Development Workflow, Governance
Removed sections: placeholder principle and section titles
Follow-up TODOs: none.
-->
# ContosoDashboard Constitution

## Core Principles

### I. Training-Only Scope

ContosoDashboard MUST remain a training and demonstration application. The repository MUST NOT
present mock authentication, seeded accounts, local SQLite data, or simplified security controls
as production-ready. Documentation and interfaces MUST distinguish educational limitations from
real-world requirements. Production migration MUST require a separate review of identity,
passwordless or MFA authentication, authorization, auditing, encryption, resilience, privacy,
compliance, and operational security.

### II. Offline-First .NET 8 Architecture

The application MUST remain buildable and runnable offline with the .NET 8 SDK, ASP.NET Core 8,
Blazor Server, and Entity Framework Core 8. SQLite MUST remain the default local database and
the primary source of application state in training scenarios. Features MUST NOT require external
cloud services or network connectivity unless that dependency is explicitly approved and
isolated behind a replaceable implementation.

### III. Layered, Maintainable Application Structure

Models, EF Core data access, application services, Razor/Blazor presentation, and configuration
MUST maintain clear boundaries. Blazor pages MUST delegate business operations and authorization
decisions to services rather than embedding data-access rules in UI event handlers. Public
service contracts MUST be interfaces so implementations remain independently testable and
replaceable. New code MUST follow existing namespace and dependency-injection conventions and
MUST remain understandable in the educational context.

### IV. Defense-in-Depth Authorization

Every protected page MUST enforce authorization, and every operation that reads or changes
personal or project-owned data MUST enforce authorization again in the application service.
Claims, role policies, project membership, ownership, and object identity MUST be checked
before data access. The system MUST use allow/deny behavior that fails closed and MUST prevent
insecure direct object reference. Page authorization alone MUST NOT be treated as sufficient.

### V. Explicit Training Authentication Limitation

Cookie authentication and user selection in this repository MUST be used only for training and
mock scenarios. Any account chooser, seeded identity, or password-free login MUST be visibly
identified as mock authentication and MUST NOT be reused in production. Role and identity claims
MUST contain the values required by pages and services, including name identifier, name, email,
role, and department. Security features demonstrated here MUST remain paired with documented
limitations and migration requirements.

### VI. EF Core 8 and SQLite Data Integrity

Persistent entities and relationships MUST be modeled in `ApplicationDbContext` with EF Core 8
using explicit keys, relationships, delete behavior, indexes, and seed data appropriate to the
training database. Application mutations MUST use async EF Core operations and complete them
through `SaveChangesAsync` so local state remains consistent. Schema and seed changes MUST be
reviewed for existing data and SQLite compatibility; `EnsureCreated` MUST remain suitable only
for development or training scenarios until a migration strategy is adopted. Raw SQL MUST be
avoided unless it is justified and parameterized.

### VII. Migration-Friendly Infrastructure Abstraction

Infrastructure capabilities that can be replaced, including file storage and external identity or
cloud services, MUST be behind interfaces and dependency injection. Training implementations
MUST use local or in-process dependencies, while configuration or implementation swaps MUST
enable future migration without moving business rules or authorization checks into infrastructure
code. Relative, portable paths and stable entity identifiers MUST be preferred for local SQLite
and future cloud storage implementations.

### VIII. Testable, Accessible, and Observable Changes

Each feature change MUST include focused automated tests for authorization, service behavior,
data access, and UI-visible outcomes when an appropriate test framework exists. Tests MUST cover
success paths and denied, missing-object, invalid-input, and failure scenarios for security-sensitive
operations. Pages and forms MUST provide clear loading, success, validation, and error states;
progressive enhancement MUST NOT be substituted for server-side validation. Logging MUST capture
operational failures without exposing credentials, tokens, secrets, or protected content.

## Additional Constraints

- The supported stack is **.NET 8 / ASP.NET Core 8, Blazor Server, EF Core 8, SQLite, Razor
  Pages, and Bootstrap 5**. Package and framework upgrades require a compatibility and security
  review of the Blazor Server and authentication configuration.
- The default connection MUST remain local SQLite. Database files, upload paths, generated
  artifacts, and secrets MUST remain outside web-accessible locations unless serving is explicitly
  mediated by an authorized endpoint.
- External identities and cloud SDKs MUST NOT be mandatory for core training workflows.
- Secrets, credentials, production connection strings, and private keys MUST NOT be committed.
- Input validation, file type and size restrictions, and unique storage names MUST be enforced for
  file-management features. Files MUST never use user-supplied names as storage paths.
- Service operations MUST be asynchronous for database and I/O work. EF Core navigation properties
  and queries MUST be shaped to avoid avoidable N+1 query behavior.
- Existing public roles—Employee, TeamLead, ProjectManager, and Administrator—MUST retain
  least-privilege semantics unless an amendment defines a changed hierarchy.

## Development Workflow

- Feature work MUST begin with a written specification that records scope, non-goals, acceptance
  criteria, data changes, authorization rules, and offline behavior.
- Implementation plans MUST identify affected models, DbContext mappings, services, Razor/Blazor
  pages, and tests before source changes begin.
- Security-sensitive changes MUST include a denial scenario and an IDOR or ownership scenario in
  the test plan. Authentication mock limitations MUST be restated in the specification or code
  documentation when the affected feature changes identity assumptions.
- Every change MUST be validated with the relevant build and tests. For a change without an
  existing test project or runnable test suite, the pull request MUST document the verification
  performed and its limitations.
- Reviewers MUST verify constitution compliance, configuration safety, user isolation, data
  portability, offline operation, and any migration impact before approval.
- Complexity MUST be justified in the specification or plan. Simpler code that preserves security,
  maintainability, and testability is preferred over infrastructure introduced only for hypothetical
  requirements.

## Governance

This constitution supersedes informal repository conventions for features governed by this
document. Contributors MUST use it when defining specifications, implementation plans, source
changes, security controls, and reviews. Amendments require a documented proposal, rationale,
version decision, migration or rollout plan when behavior changes, and approval by the repository
maintainers.

Semantic versioning applies:

- **MAJOR** changes remove or redefine a principle or establish backward-incompatible governance.
- **MINOR** changes add a principle or materially expand the requirements for a section.
- **PATCH** changes clarify wording, correct defects, or make non-semantic refinements.

Compliance MUST be reviewed for every pull request. Review records MUST cite the relevant
principle, additional constraint, or development-workflow rule for exceptions. Unjustified
exceptions are invalid. The constitution MUST be re-reviewed after migration to a production
identity provider, replacement of SQLite, introduction of cloud storage or external services,
or adoption of a database migration system.

**Version**: 1.0.0 | **Ratified**: 2026-12-16 | **Last Amended**: 2026-12-16
