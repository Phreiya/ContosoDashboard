# Document Service Contract

This interface contract describes application operations; it is independent of Blazor event handlers and infrastructure implementations.

## Types

- `DocumentUploadRequest`: title, description, category, optional project ID, optional task ID, tags, file name, content type, size, and stream.
- `DocumentUpdateRequest`: title, description, category, and tags.
- `DocumentReplacementRequest`: file name, content type, size, and stream.
- `DocumentListRequest`: category, project, date range, sort, page, and page size.
- `DocumentSearchRequest`: query and paging.
- `DocumentShareRequest`: optional recipient user ID and optional team key.

## Operations

- `GetMyDocumentsAsync(requestingUserId, request)`
- `GetProjectDocumentsAsync(requestingUserId, projectId, request)`
- `SearchAuthorizedDocumentsAsync(requestingUserId, request)`
- `GetDocumentAsync(requestingUserId, documentId)`
- `UploadAsync(requestingUserId, request)`
- `UpdateMetadataAsync(requestingUserId, documentId, request)`
- `ReplaceFileAsync(requestingUserId, documentId, request)`
- `DeleteAsync(requestingUserId, documentId)`
- `ShareAsync(requestingUserId, documentId, request)`
- `GetDownloadStreamAsync(requestingUserId, documentId)`
- `GetPreviewStreamAsync(requestingUserId, documentId)`
- `GetRecentDocumentsAsync(requestingUserId, limit=5)`
- `GetDocumentReportAsync(requestingUserId, reportRequest)`

## Authorization

Every operation receiving a document or project identity must verify access again in the service. Hidden or unauthorized objects must not reveal existence. Upload to a project requires project membership or Project Manager/Administrator authority. Editing/replacement/deletion is limited to the owner, or Project Manager for project documents where permitted. Sharing is limited to owners and authorized project managers.

## Failure Behavior

- Invalid input returns a validation result with a clear field/reason.
- Unsupported type/size or scan failure returns a reject result and creates neither metadata nor permanent storage.
- Storage failure creates no metadata.
- Metadata failure deletes the new stored file.
- Missing or unauthorized documents return denied/not-found behavior consistently.
- Download or preview of unsupported preview types returns a clear fallback-to-download response.

