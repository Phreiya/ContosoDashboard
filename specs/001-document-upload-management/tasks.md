# Tasks: Document Upload and Management

**Input**: Design documents from `/workspaces/ContosoDashboard/specs/001-document-upload-management/`
**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `contracts/`

**Tests**: The feature specification does not make test-first delivery mandatory, but the constitution requires focused automated tests for authorization and failure behavior. Tests are therefore included in implementation phases.

**Organization**: Tasks are grouped by user story so that each story can be implemented and validated independently.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel with other [P] tasks when file and dependency boundaries differ.
- **[Story]**: Maps a task to `US1`, `US2`, `US3`, or `US4`.
- Every task includes an exact repository file path.

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Initialize test/build structure and feature configuration.

- [ ] T001 Create test project structure in `tests/ContosoDashboard.UnitTests/ContosoDashboard.UnitTests.csproj` and `tests/ContosoDashboard.IntegrationTests/ContosoDashboard.IntegrationTests.csproj`.
- [ ] T002 [P] Add xUnit, EF Core SQLite, and bUnit package references to `ContosoDashboard/ContosoDashboard.csproj`, `tests/ContosoDashboard.UnitTests/ContosoDashboard.UnitTests.csproj`, and `tests/ContosoDashboard.IntegrationTests/ContosoDashboard.IntegrationTests.csproj`.
- [ ] T003 [P] Add local document storage and scanner configuration sections to `ContosoDashboard/appsettings.json` and `ContosoDashboard/appsettings.Development.json`.
- [ ] T004 [P] Create the local document storage directory root outside `ContosoDashboard/wwwroot/` and document the runtime path in `ContosoDashboard/README.md` or `README.md`.
- [ ] T005 [P] Add document feature constants and the 25 MB allowlist configuration type in `ContosoDashboard/Services/DocumentConstants.cs`.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish domain entities, database mappings, storage abstractions, and authorization infrastructure required by every user story.

**CRITICAL**: No user-story implementation begins until this phase is complete.

- [ ] T006 Create `Document`, `DocumentShare`, `DocumentTag`, and `DocumentActivity` entities with all required keys, navigations, validation attributes, and exact constraints from `data-model.md` in `ContosoDashboard/Models/Document.cs`, `ContosoDashboard/Models/DocumentShare.cs`, `ContosoDashboard/Models/DocumentTag.cs`, and `ContosoDashboard/Models/DocumentActivity.cs`; cite `data-model.md` `Document.Title`, `Document.Description`, `Document.Category`, `Document.UploaderUserId`, `Document.ProjectId`, `Document.TaskId`, `Document.StoragePath`, `Document.OriginalFileName`, `Document.FileSizeBytes`, `Document.FileType`, `Document.UploadDateUtc`, `Document.UpdatedDateUtc`, `DocumentShare.DocumentShareId`, `DocumentShare.DocumentId`, `DocumentShare.RecipientUserId`, `DocumentShare.TeamKey`, `DocumentShare.SharedByUserId`, `DocumentShare.SharedAtUtc`, `DocumentTag.DocumentTagId`, `DocumentTag.DocumentId`, `DocumentTag.Tag`, `DocumentActivity.DocumentActivityId`, `DocumentActivity.DocumentId`, `DocumentActivity.ActorUserId`, `DocumentActivity.Action`, `DocumentActivity.OccurredAtUtc`, and `DocumentActivity.Details`.
- [ ] T007 [P] Add `Document`, `DocumentShare`, `DocumentTag`, and `DocumentActivity` DbSets and configure relationships, constrained delete behavior, indexes, and required mutual-exclusion validation hooks in `ContosoDashboard/Data/ApplicationDbContext.cs`.
- [ ] T008 [P] Add navigation collections for documents to existing project, task, and user models in `ContosoDashboard/Models/Project.cs`, `ContosoDashboard/Models/TaskItem.cs`, and `ContosoDashboard/Models/User.cs`.
- [ ] T009 [P] Define document upload, update, replacement, list, search, share, report, result, and stream DTO contracts in `ContosoDashboard/Services/DocumentServiceContracts.cs`.
- [ ] T010 [P] Define `IFileStorageService` and implement GUID-based, outside-`wwwroot` local storage operations in `ContosoDashboard/Services/IFileStorageService.cs` and `ContosoDashboard/Services/LocalFileStorageService.cs`.
- [ ] T011 [P] Define `ILocalMalwareScanner` and implement an explicit-clean local scanner testable through DI in `ContosoDashboard/Services/ILocalMalwareScanner.cs` and `ContosoDashboard/Services/LocalMalwareScanner.cs`.
- [ ] T012 Define `IDocumentService` from `contracts/document-service.md`, including authorized list/search/get/upload/update/replace/delete/share/download/preview/report operations, in `ContosoDashboard/Services/IDocumentService.cs`.
- [ ] T013 Implement service-level current-user, owner, project-member, project-manager, sharing, role, and missing-object authorization helpers in `ContosoDashboard/Services/DocumentAuthorization.cs`.
- [ ] T014 Register document, storage, scanner, notification, and HTTP services and configuration options in `ContosoDashboard/Program.cs`.
- [ ] T015 [P] Add reusable unit-test database factory and fixture seed data in `tests/ContosoDashboard.UnitTests/TestDbContextFactory.cs` and `tests/ContosoDashboard.IntegrationTests/Fixture.cs`.
- [ ] T016 [P] Add denied and missing-object document contract test doubles and scanner/storage test doubles in `tests/ContosoDashboard.UnitTests/DocumentTestDoubles.cs`.

**Checkpoint**: Database mappings, service contracts, storage/scanner abstractions, and authorization infrastructure are ready for independent user-story work.

---

## Phase 3: User Story 1 - Upload and Securely Store a Document (Priority: P1) 🎯 MVP

**Goal**: Allow an authenticated employee to validate, scan, upload, and store one or more supported documents without creating orphaned metadata or files.

**Independent Test**: Log in as an employee, upload a valid PDF or PNG of 25 MB or less, and verify metadata, GUID storage, success feedback, and authorized availability.

### Tests for User Story 1

- [ ] T017 [P] [US1] Add upload success and batch partial-rejection tests in `tests/ContosoDashboard.UnitTests/DocumentUploadTests.cs`.
- [ ] T018 [P] [US1] Add unsupported/MIME-mismatched/oversized and title-category validation tests in `tests/ContosoDashboard.UnitTests/DocumentUploadValidationTests.cs`.
- [ ] T019 [P] [US1] Add unavailable, failed, timed-out, and invalid malware-result tests in `tests/ContosoDashboard.UnitTests/DocumentScannerFailClosedTests.cs`.
- [ ] T020 [P] [US1] Add storage and metadata rollback tests in `tests/ContosoDashboard.UnitTests/DocumentUploadRollbackTests.cs`.
- [ ] T021 [P] [US1] Add end-to-end upload and failure-state bUnit tests in `tests/ContosoDashboard.IntegrationTests/DocumentsUploadPageTests.cs`.

### Implementation for User Story 1

- [ ] T022 [US1] Implement bounded temporary-copy validation, explicit clean scan, GUID storage, metadata save, activity logging, rollback, and per-file batch results in `ContosoDashboard/Services/DocumentService.cs`; enforce `data-model.md` `Document.Title`, `Document.Description`, `Document.Category`, `Document.FileSizeBytes`, `Document.FileType`, `Document.StoragePath`, `Document.OriginalFileName`, `Document.UploadDateUtc`, and `Document.UpdatedDateUtc`.
- [ ] T023 [P] [US1] Implement upload allowlist/MIME consistency, title/category, 25 MB, and fail-closed scan checks in `ContosoDashboard/Services/DocumentUploadValidator.cs`.
- [ ] T024 [P] [US1] Create the authorized batch upload page with `InputFile`, progress, success, and clear per-file error states in `ContosoDashboard/Pages/Documents.razor`.
- [ ] T025 [P] [US1] Add reusable document metadata/tag input components in `ContosoDashboard/Shared/DocumentUploadForm.razor` and `ContosoDashboard/Shared/DocumentTagEditor.razor`.
- [ ] T026 [US1] Persist normalized tags and prevent duplicate document/tag pairs in `ContosoDashboard/Services/DocumentService.cs`, referencing `data-model.md` `DocumentTag.Tag`.
- [ ] T027 [US1] Add upload and notification activity records through the existing notification service in `ContosoDashboard/Services/DocumentService.cs`, referencing `data-model.md` `DocumentActivity.Action`.
- [ ] T028 [US1] Add the Documents page route and upload service to application navigation in `ContosoDashboard/Shared/NavMenu.razor`.

**Checkpoint**: User Story 1 supports independently testable secure batch upload and rollback.

---

## Phase 4: User Story 2 - Organize, Find, and Preview Documents (Priority: P1)

**Goal**: Provide authorized My Documents and project views with filtering, sorting, bounded search, download, and preview.

**Independent Test**: Seed authorized and unauthorized documents, exercise My Documents/project/search, and verify previews/downloads are denied for direct-object access by unauthorized users.

### Tests for User Story 2

- [ ] T029 [P] [US2] Add owner, project-member, share-recipient, Project Manager, Administrator, and denied IDOR authorization tests in `tests/ContosoDashboard.UnitTests/DocumentAuthorizationTests.cs`.
- [ ] T030 [P] [US2] Add list/filter/sort/search and unauthorized-result-exclusion tests in `tests/ContosoDashboard.UnitTests/DocumentSearchTests.cs`.
- [ ] T031 [P] [US2] Add download/preview endpoint authorization and unsupported-preview fallback tests in `tests/ContosoDashboard.IntegrationTests/DocumentEndpointTests.cs`.
- [ ] T032 [P] [US2] Add 500-document paging/search and preview-state bUnit tests in `tests/ContosoDashboard.IntegrationTests/DocumentsBrowsePageTests.cs`.

### Implementation for User Story 2

- [ ] T033 [US2] Implement authorized EF query composition for My Documents, project documents, and paging/bounded sorting in `ContosoDashboard/Services/DocumentService.cs`.
- [ ] T034 [P] [US2] Implement authorized title, description, tag, uploader, and project-name search in `ContosoDashboard/Services/DocumentSearchService.cs`.
- [ ] T035 [P] [US2] Build My Documents and project/shared document views with filters, sorting, pagination, download, and preview actions in `ContosoDashboard/Pages/Documents.razor`, `ContosoDashboard/Pages/SharedWithMe.razor`, and `ContosoDashboard/Pages/ProjectDetails.razor`.
- [ ] T036 [P] [US2] Implement safe authorized download and preview streaming endpoints, consistent 403/404 behavior, allowlisted content types, and download fallback in `ContosoDashboard/Endpoints/DocumentEndpoints.cs`, honoring `contracts/document-download.md`.
- [ ] T037 [US2] Implement `GetDownloadStreamAsync` and `GetPreviewStreamAsync` authorization in `ContosoDashboard/Services/DocumentService.cs`.
- [ ] T038 [P] [US2] Add accessible loading, empty, unauthorized, unsupported-preview, and error states to `ContosoDashboard/Pages/Documents.razor` and `ContosoDashboard/Pages/SharedWithMe.razor`.
- [ ] T039 [US2] Register authorized `/documents/{documentId}/download` and `/documents/{documentId}/preview` routes in `ContosoDashboard/Program.cs`.
- [ ] T040 [US2] Add bounded result indexes and mapped relationships in `ContosoDashboard/Data/ApplicationDbContext.cs` for uploader, project, task, upload date, category, and share targets.
- [ ] T041 [US2] Log download activity without content or secrets in `ContosoDashboard/Services/DocumentService.cs`, citing `data-model.md` `DocumentActivity.Action` and `DocumentActivity.Details`.

**Checkpoint**: User Story 2 provides independently testable authorized browsing, searching, downloading, and previewing.

---

## Phase 5: User Story 3 - Manage and Share Authorized Documents (Priority: P2)

**Goal**: Let owners and permitted Project Managers edit, replace, share, and permanently delete documents with in-app notifications and audit records.

**Independent Test**: As owner, Project Manager, and unauthorized roles, exercise edit, replacement, sharing, deletion confirmation, and notification behavior.

### Tests for User Story 3

- [ ] T042 [P] [US3] Add owner and Project Manager edit/replacement/delete authorization tests in `tests/ContosoDashboard.UnitTests/DocumentManagementAuthorizationTests.cs`.
- [ ] T043 [P] [US3] Add replacement storage swap and old-file cleanup tests in `tests/ContosoDashboard.UnitTests/DocumentReplacementTests.cs`.
- [ ] T044 [P] [US3] Add permanent deletion cleanup and retained audit tests in `tests/ContosoDashboard.UnitTests/DocumentDeletionTests.cs`.
- [ ] T045 [P] [US3] Add named-user/team sharing mutual-exclusion and recipient-notification tests in `tests/ContosoDashboard.UnitTests/DocumentSharingTests.cs`.
- [ ] T046 [P] [US3] Add edit, replacement, share, and confirmed-delete bUnit tests in `tests/ContosoDashboard.IntegrationTests/DocumentManagementPageTests.cs`.

### Implementation for User Story 3

- [ ] T047 [US3] Implement metadata editing and tag replacement in `ContosoDashboard/Services/DocumentService.cs`, enforcing `data-model.md` `Document.Title`, `Document.Description`, `Document.Category`, and `DocumentTag.Tag`.
- [ ] T048 [US3] Implement replacement transaction and rollback: store first, save path update, delete prior file only after success in `ContosoDashboard/Services/DocumentService.cs`; cite `data-model.md` `Document.StoragePath`.
- [ ] T049 [US3] Implement permanent deletion confirmation behavior, file deletion, metadata/tag/share cleanup, and retained delete activity in `ContosoDashboard/Services/DocumentService.cs`; cite `data-model.md` `DocumentActivity.DocumentId`.
- [ ] T050 [P] [US3] Implement named-user/team share validation and authorization in `ContosoDashboard/Services/DocumentService.cs`; enforce `data-model.md` `DocumentShare.RecipientUserId` and `DocumentShare.TeamKey` mutual exclusivity.
- [ ] T051 [P] [US3] Create a share grants screen and user/team recipient controls in `ContosoDashboard/Pages/DocumentDetails.razor`.
- [ ] T052 [P] [US3] Add edit/replacement controls and confirmation dialogs to `ContosoDashboard/Pages/DocumentDetails.razor`.
- [ ] T053 [US3] Create shared recipient notifications and project-new-document notifications using `ContosoDashboard/Services/NotificationService.cs` and `ContosoDashboard/Models/Notification.cs`.
- [ ] T054 [US3] Add share, edit, replace, and delete activity records in `ContosoDashboard/Services/DocumentService.cs`, citing `data-model.md` `DocumentActivity.Action`, `DocumentActivity.ActorUserId`, and `DocumentActivity.OccurredAtUtc`.
- [ ] T055 [US3] Extend `ContosoDashboard/Pages/Notifications.razor` to display document-share and project-document notification types without changing existing role semantics.

**Checkpoint**: User Story 3 supports independent, authorized metadata/replacement/sharing/deletion workflows.

---

## Phase 6: User Story 4 - Integrate Tasks, Dashboard, and Reporting (Priority: P2)

**Goal**: Connect documents to tasks and projects, add recent/count dashboard reporting, and provide Administrator reporting views.

**Independent Test**: Upload a task document, confirm inherited project association and task/project visibility, verify the five latest dashboard documents/count, and generate report data as Administrator only.

### Tests for User Story 4

- [ ] T056 [P] [US4] Add task-inheritance and direct-task-upload authorization tests in `tests/ContosoDashboard.UnitTests/DocumentTaskIntegrationTests.cs`.
- [ ] T057 [P] [US4] Add recent-five/count and project notification tests in `tests/ContosoDashboard.UnitTests/DocumentDashboardTests.cs`.
- [ ] T058 [P] [US4] Add Administrator-only report tests in `tests/ContosoDashboard.UnitTests/DocumentReportTests.cs`.
- [ ] T059 [P] [US4] Add task/project/dashboard/report bUnit tests in `tests/ContosoDashboard.IntegrationTests/DocumentIntegrationPageTests.cs`.

### Implementation for User Story 4

- [ ] T060 [US4] Implement task document lookup and inherited task project association in `ContosoDashboard/Services/DocumentService.cs`, enforcing `data-model.md` `Document.ProjectId` and `Document.TaskId`.
- [ ] T061 [P] [US4] Add task document lists and direct upload controls to `ContosoDashboard/Pages/Tasks.razor`.
- [ ] T062 [P] [US4] Add authorized project document lists and direct upload controls to `ContosoDashboard/Pages/ProjectDetails.razor`.
- [ ] T063 [P] [US4] Add the five latest owned documents and document count to `ContosoDashboard/Pages/Index.razor` and `ContosoDashboard/Services/DashboardService.cs`.
- [ ] T064 [P] [US4] Implement most-uploaded types, active uploaders, and access-pattern report queries in `ContosoDashboard/Services/DocumentReportService.cs`.
- [ ] T065 [US4] Add an Administrator-only report page in `ContosoDashboard/Pages/DocumentReports.razor` with least-privilege authorization.
- [ ] T066 [US4] Extend `ContosoDashboard/Data/ApplicationDbContext.cs` navigation mappings for task/project/user document collections and reporting indexes.
- [ ] T067 [US4] Add project-member and Project Manager notifications for new project documents in `ContosoDashboard/Services/DocumentService.cs`.
- [ ] T068 [US4] Ensure dashboard widget and task/project document lists remain within the 500-document, 2-second list/search performance targets in `ContosoDashboard/Pages/Index.razor`, `ContosoDashboard/Pages/Tasks.razor`, and `ContosoDashboard/Pages/ProjectDetails.razor`.

**Checkpoint**: Task, project, dashboard, notification, and Administrator reporting integrations are complete and independently testable.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Complete observability, accessibility, performance validation, documentation, and repository verification.

- [ ] T069 [P] Run a clean .NET restore/build and address compile warnings in `ContosoDashboard/ContosoDashboard.csproj`.
- [ ] T070 [P] Run unit and integration test projects and document existing limitations in `tests/ContosoDashboard.UnitTests/`, `tests/ContosoDashboard.IntegrationTests/`, and `README.md`.
- [ ] T071 [P] Validate 25 MB upload, 500-document list/search, and preview timing in `specs/001-document-upload-management/quickstart.md`.
- [ ] T072 [P] Review CSP and endpoint headers to prevent inline/static document exposure in `ContosoDashboard/Program.cs` and `ContosoDashboard/Endpoints/DocumentEndpoints.cs`.
- [ ] T073 [P] Verify and document mock-authentication limitations and role semantics in `README.md` and `ContosoDashboard/Pages/Documents.razor`.
- [ ] T074 [P] Add operational logging that excludes file content, credentials, secrets, and storage paths from `ContosoDashboard/Services/DocumentService.cs` and `ContosoDashboard/Services/LocalFileStorageService.cs`.
- [ ] T075 [P] Add accessibility labels, loading indicators, keyboard focus, and clear feedback to `ContosoDashboard/Pages/Documents.razor`, `ContosoDashboard/Pages/DocumentDetails.razor`, `ContosoDashboard/Pages/SharedWithMe.razor`, and `ContosoDashboard/Pages/DocumentReports.razor`.
- [ ] T076 [P] Verify all task IDs and exact file references in `specs/001-document-upload-management/tasks.md`.
- [ ] T077 [P] Run final quickstart validation and update `specs/001-document-upload-management/quickstart.md` with any verified environment-specific scanner command or storage setting.
- [ ] T078 [P] Review all changed files for offline operation and absence of Azure/cloud SDK dependencies in `ContosoDashboard/`, `tests/`, and `README.md`.

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies; start immediately.
- **Foundational (Phase 2)**: Depends on Setup completion; blocks all user stories.
- **User Stories (Phase 3+)**: Begin only after Foundational completion.
  - US1 and US2 may proceed in parallel after foundational work.
  - US3 depends on US1 entities/upload and US2 authorization/list behavior.
  - US4 depends on the foundational models plus US1 upload and US2 list access.
- **Polish (Final Phase)**: Depends on all selected user stories being complete.

### User Story Dependencies

- **US1 (P1)**: No story dependency; provides upload and storage foundation.
- **US2 (P1)**: Depends on US1 document entities and stored documents; no dependency on US3.
- **US3 (P2)**: Depends on US1 stored documents and US2 authorization/list behavior.
- **US4 (P2)**: Depends on US1 upload, US2 document access, and existing task/project/dashboard services.

### Within Each User Story

- Tests are written first and must fail before implementation.
- Models and mappings precede services.
- Services precede pages and endpoints.
- Authorization is implemented before UI success behavior.
- Story checkpoints are validated before moving to the next priority.

## Parallel Opportunities

- T002-T005 can run independently after project creation.
- T007-T011 and T015-T016 can run in parallel after core entity contracts are defined.
- US1 test tasks T017-T021 can run in parallel.
- US1 components T024-T025 can be developed alongside upload validation T023.
- US2 authorization/search/endpoint test tasks T029-T032 can run in parallel.
- US2 search T034, endpoint T036, and UI T035/T038 can be parallelized after the contracts stabilize.
- US3 test tasks T042-T046 can run in parallel.
- US3 share T050, details UI T051-T052, and notification T053 can proceed independently after service contracts are stable.
- US4 test tasks and separate task/project/dashboard/report implementation tasks can run in parallel.

## Parallel Example: User Story 1

```text
T017 DocumentUploadTests.cs
T018 DocumentUploadValidationTests.cs
T019 DocumentScannerFailClosedTests.cs
T020 DocumentUploadRollbackTests.cs
T023 DocumentUploadValidator.cs
T024 Documents.razor
T025 DocumentUploadForm.razor + DocumentTagEditor.razor
```

## Parallel Example: User Story 2

```text
T029 DocumentAuthorizationTests.cs
T030 DocumentSearchTests.cs
T031 DocumentEndpointTests.cs
T034 DocumentSearchService.cs
T036 DocumentEndpoints.cs
T038 Documents.razor + SharedWithMe.razor
```

## Parallel Example: User Story 3

```text
T042-T046 management/share tests
T050 share validation
T051 share UI
T052 edit/replace/delete UI
T053 notification integration
```

## Parallel Example: User Story 4

```text
T056-T059 integration/unit tests
T061 task UI
T062 project UI
T063 dashboard widget
T064 report queries
T066 report page
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup.
2. Complete Phase 2: Foundational.
3. Complete Phase 3: User Story 1.
4. Stop and validate successful upload, rejection, scanner fail-closed, and rollback independently.
5. Deploy/demo the upload MVP only if validation passes.

### Incremental Delivery

1. Finish Setup and Foundational work.
2. Add US1 and validate secure upload.
3. Add US2 and validate browsing/search/download/preview.
4. Add US3 and validate management/sharing/deletion.
5. Add US4 and validate task/dashboard/report integration.
6. Finish cross-cutting polish and quickstart validation.

### Parallel Team Strategy

1. The team completes Setup and Foundational together.
2. Developer A implements US1 upload.
3. Developer B implements US2 search and endpoints.
4. Developer C implements US3 management and sharing.
5. Developer D implements US4 task/dashboard/report integration after shared contracts stabilize.

---

## Notes

- Tasks marked `[P]` use separate files or independent work products and have no incomplete prerequisite task in their own execution group.
- `[US1]` through `[US4]` labels are used only in user-story phases.
- Every implementation task uses an exact repository path.
- The data-model constrained-field citations use `data-model.md` plus exact `Entity.field` names.
- Tests that exercise denied, missing, invalid, rollback, and IDOR behavior must remain in the final suite.
- Commit after each task or logical group.
