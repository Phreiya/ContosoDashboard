# Phase 1: Data Model

## Document

Represents one uploaded file and its metadata.

| Field | Type | Constraints / Notes |
|---|---|---|
| DocumentId | int | Primary key |
| Title | string | Required, maximum 255 |
| Description | string? | Maximum 2000 |
| Category | string | Required; predefined values from the specification |
| UploaderUserId | int | Required foreign key to User |
| ProjectId | int? | Optional foreign key to Project |
| TaskId | int? | Optional foreign key to TaskItem |
| StoragePath | string | Required, relative/portable, GUID-based, outside `wwwroot` |
| OriginalFileName | string | Metadata only; never used as a storage path |
| FileSizeBytes | long | Required; maximum 25 MB |
| FileType | string | Required MIME type; maximum 255 |
| UploadDateUtc | DateTime | Required |
| UpdatedDateUtc | DateTime | Required |

Relationships: uploader, optional project/task, tags, shares, and activity records.

## DocumentShare

Represents a named-user or named-team grant.

| Field | Type | Constraints / Notes |
|---|---|---|
| DocumentShareId | int | Primary key |
| DocumentId | int | Required foreign key |
| RecipientUserId | int? | Mutually exclusive with TeamKey |
| TeamKey | string? | Mutually exclusive with RecipientUserId; bounded team identifier |
| SharedByUserId | int | Required foreign key |
| SharedAtUtc | DateTime | Required |

Initial team targets use an existing team identifier such as department or project membership key; the chosen key is resolved at authorization time.

## DocumentTag

Represents normalized custom tags for search.

| Field | Type | Constraints / Notes |
|---|---|---|
| DocumentTagId | int | Primary key |
| DocumentId | int | Required foreign key |
| Tag | string | Required, normalized, maximum 100 |

Duplicate document/tag pairs are prohibited.

## DocumentActivity

Stores operational audit records.

| Field | Type | Constraints / Notes |
|---|---|---|
| DocumentActivityId | int | Primary key |
| DocumentId | int? | Nullable because deletion records may outlive the document? |
| ActorUserId | int | Required foreign key |
| Action | string | Upload, download, delete, share, replace, or edit |
| OccurredAtUtc | DateTime | Required |
| Details | string? | Optional bounded operational context; no file content or secrets |

For permanent deletion, the activity record remains while the document and file are removed. Project/document identifiers are snapshot values where needed for later reporting.

## Existing Entity Extensions

- `Project`: documents collection and project-level document access are available through Document.ProjectId.
- `TaskItem`: documents collection and task inheritance are available through Document.TaskId.
- `User`: uploaded documents, shared recipients, and activity records are available through foreign-key relationships.
- `ProjectMember`: determines project-team access where a document is attached to a project.

## Relationships and Delete Behavior

- Deleting a document deletes its tags and shares.
- Deleting a document is permanent and does not use soft-delete state.
- Activity records remain; any foreign key to Document may be restricted or null depending on audit retention.
- Deleting a user/project/task follows existing entity policy and must not leave orphaned document access or storage paths. Unavailable owners/projects/tasks are handled as denied or unassociated according to implementation validation.

## Validation Rules

- Title and category are required.
- File size is 1 byte through 25 MB inclusive.
- Extension and MIME type must appear in the allowlist; content must be consistent with supported document/image classes.
- Storage path is generated with `Guid`; original names are never used.
- `StoragePath` is unique.
- `TeamKey` and `RecipientUserId` cannot both be set or both be unset.
- Malware result must be explicit pass; unavailable, failed, timed-out, or invalid scan results reject the upload.

## State and Transitions

1. **Selected**: browser file and metadata are validated.
2. **Scanning**: local scan is requested; any non-pass result rejects.
3. **Stored**: file exists under the generated storage identifier.
4. **Recorded**: EF metadata is saved successfully.
5. **Replaced**: replacement file is stored and metadata/path is swapped transactionally.
6. **Deleted**: file and metadata are removed permanently after confirmation.

