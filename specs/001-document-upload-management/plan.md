# Implementation Plan: Document Upload and Management

**Branch**: `001-document-upload-management` | **Date**: 2026-12-16 | **Spec**: [Document Upload and Management specification](spec.md)
**Input**: Feature specification from `/specs/001-document-upload-management/spec.md`

## Summary

Add secure, offline document upload and management to the existing .NET 8 Blazor Server application. Implement EF Core/SQLite metadata and activity entities, replaceable local file storage, fail-closed local malware scanning, service-level authorization, authorized download/preview endpoints, document browsing/search/share workflows, task/project integration, notifications, and reporting. The implementation will extend the existing Models, Data, Services, and Pages structure without introducing cloud dependencies or changing the mock authentication model.

## Technical Context

**Language/Version**: C# / .NET 8  
**Primary Dependencies**: ASP.NET Core 8, Blazor Server, EF Core 8, SQLite, Bootstrap 5  
**Storage**: Local filesystem outside `wwwroot` plus SQLite metadata  
**Testing**: xUnit, EF Core SQLite test database, and bUnit for Blazor-visible behavior  
**Target Platform**: Web, Blazor Server, offline/local training environment  
**Project Type**: Existing single web application  
**Performance Goals**: 25 MB upload within 30 seconds; list/search within 2 seconds; preview within 3 seconds for up to 500 documents  
**Constraints**: Offline-only core workflow, no Azure SDK or mandatory external service, `EnsureCreated` training database approach retained, mock authentication limitations documented  
**Scale/Scope**: Training scale; 500-document list/search scenarios; four existing roles

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Gate | Planned compliance |
|---|---|
| Training-only scope | Preserve mock authentication and clearly document training-only limitations. |
| Offline .NET 8 | Use local SQLite and local filesystem only; no Azure SDK or external network dependency. |
| Layered structure | Add domain models, EF mappings, `IDocumentService`, storage/scanner interfaces, and Razor/Blazor pages. |
| Defense-in-depth authorization | `[Authorize]` pages plus service and download/preview endpoint checks for owner, project membership/share, role, and object identity. |
| Mock authentication limitation | Reuse existing claims and role semantics; do not represent them as production authentication. |
| EF Core/SQLite integrity | Async EF operations, explicit relationships/indexes, constrained delete behavior, and cleanup after mutation failures. |
| Migration abstraction | `IFileStorageService` and local malware scanner interface are replaceable; business/authorization rules remain outside infrastructure. |
| Tests and observability | Add authorization/IDOR, validation, upload failure, sharing, deletion, and UI-state tests; log operational failures without content. |

Initial gate evaluation: PASS. No constitution exception is required.

Post-design constitution re-check: PASS. Phase 1 artifacts preserve offline operation and single-project structure; replaceable storage/scanner abstractions keep infrastructure decisions outside business rules; every protected read and mutation has service and endpoint authorization; permanent deletion, audit records, fail-closed scanning, and bounded SQLite operations are explicit. Test scope includes denied and IDOR scenarios.

## Project Structure

### Documentation (this feature)

```text
specs/001-document-upload-management/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── document-service.md
│   └── document-download.md
└── tasks.md
```

`tasks.md` is not created by `/speckit.plan`.

### Source Code (repository root)

```text
ContosoDashboard/
├── Data/
│   └── ApplicationDbContext.cs
├── Models/
│   ├── Document.cs
│   ├── DocumentShare.cs
│   ├── DocumentTag.cs
│   └── DocumentActivity.cs
├── Services/
│   ├── IDocumentService.cs
│   ├── DocumentService.cs
│   ├── IFileStorageService.cs
│   ├── LocalFileStorageService.cs
│   ├── ILocalMalwareScanner.cs
│   └── LocalMalwareScanner.cs
├── Pages/
│   ├── Documents.razor
│   ├── ProjectDetails.razor
│   └── Tasks.razor
└── Program.cs

tests/
├── ContosoDashboard.UnitTests/
└── ContosoDashboard.IntegrationTests/
```

**Structure Decision**: Extend the existing ASP.NET Core/Blazor Server project. This feature has no separate frontend/backend and does not warrant a new solution or major rewrite.

## Complexity Tracking

No Constitution Check violations are planned, so this section is intentionally empty.
