# Phase 0: Research

## Decision: Blazor Server upload workflow

- **Chosen:** Use `InputFile`, copy the browser stream to a bounded in-memory or temporary stream before any storage operation, validate title/category/size/MIME/extension, scan a temporary copy, then call the storage service and persist EF metadata.
- **Rationale:** This matches the existing Blazor Server architecture and prevents browser-file stream disposal issues. A temporary copy allows validation and scanning before permanent storage.
- **Alternatives considered:** Direct permanent write and database-first metadata were rejected because they leave orphaned files or metadata.

## Decision: Malware scan policy

- **Chosen:** Introduce `ILocalMalwareScanner` behind dependency injection. A configured local scanner must return an explicit clean result. Missing availability, timeout, execution failure, invalid result, or scan error is a reject; no permanent file or document metadata is created.
- **Rationale:** The clarified requirement is fail closed. An abstraction keeps the mock/training implementation replaceable and avoids coupling business rules to a third-party scanner.
- **Alternatives considered:** Cloud antivirus, permissive “clean when unavailable,” and storing before scan were rejected because they violate offline/fail-closed requirements.

## Decision: File storage abstraction

- **Chosen:** `IFileStorageService` with upload/download/delete operations and a local implementation rooted outside `wwwroot`; storage identifiers are GUID-based and relative/portable. EF metadata stores the portable storage identifier/path, never the original file name.
- **Rationale:** This satisfies local/offline requirements, authorization-mediated access, and future cloud migration.
- **Alternatives considered:** Static serving from `wwwroot` was rejected because it bypasses application authorization.

## Decision: EF entities and relationships

- **Chosen:** Add `Document`, `DocumentShare`, `DocumentTag`, and `DocumentActivity` to `ApplicationDbContext`. `Document.ProjectId` and `Document.TaskId` are optional foreign keys. Document ownership is `UploaderUserId`; shares may target a user or a team key.
- **Rationale:** Integer keys match existing entities, normalized tags and explicit shares support search and authorization, and task/project associations remain optional.
- **Alternatives considered:** Storing tags/shares as comma-separated text was rejected because it complicates authorization and searching.

## Decision: Authorization

- **Chosen:** Enforce page authorization and repeat checks in `DocumentService` and download/preview endpoints. Access is allowed for document owner, share recipient, project member/project manager, or Administrator according to existing role semantics. Direct object lookup without access returns denied/not-found behavior.
- **Rationale:** This implements constitution defense-in-depth and SC-009.
- **Alternatives considered:** Page-only or role-only checks were rejected because they permit direct-object and project boundary bypass.

## Decision: Upload rollback and replacement

- **Chosen:** Generate a GUID storage identifier first, scan a temporary copy, store locally, then save metadata in `SaveChangesAsync`. If metadata save fails, delete the newly stored file. For replacement, store the replacement first, save the metadata/path update, and delete the prior file only after the database update succeeds.
- **Rationale:** This avoids orphaned metadata and prevents an incorrect path or old file loss.
- **Alternatives considered:** Database-first insertion was rejected because it can create metadata that is not backed by a file.

## Decision: Search and performance

- **Chosen:** Build one authorized EF query combining title, description, tag text, uploader name, and project name, with explicit indexes on uploader, project, task, upload date, category, and share targets. Use paging and bounded result sizes.
- **Rationale:** Search remains within SQLite and avoids loading unauthorized records or unrelated large result sets.
- **Alternatives considered:** Loading all documents before authorization/filtering was rejected for security and performance.

## Decision: Tests

- **Chosen:** Add focused xUnit tests with a real SQLite test database, plus bUnit only if it fits the existing offline training environment. Cover successful upload, invalid/oversized/MIME mismatch, unavailable/failed scan, storage and metadata rollback, owner/project/share authorization, IDOR, replacement, deletion, notification, search, and preview/download states.
- **Rationale:** The constitution requires focused security-sensitive and UI-visible tests.
- **Alternatives considered:** No test project was rejected because the repository has no existing test framework and the feature is security-sensitive.

