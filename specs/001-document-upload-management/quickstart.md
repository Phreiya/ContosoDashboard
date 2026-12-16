# Phase 1: Quickstart Validation

## Prerequisites

- .NET 8 SDK
- Existing SQLite training database
- Existing mock login with NameIdentifier, Name, Email, Role, and Department claims
- Local storage root configured outside `wwwroot`
- A configured local malware scanner or test double that explicitly reports clean or infected

## Start the Application

```bash
cd /workspaces/ContosoDashboard/ContosoDashboard
dotnet restore
dotnet run
```

Open the local HTTPS/HTTP URL shown by `dotnet run`, then select a training user at `/login`.

## Upload and Verify

1. Select a supported PDF or PNG of 25 MB or less.
2. Enter title and category.
3. Optionally select a project and add tags.
4. Start the upload and verify progress and success/error feedback.
5. Open My Documents and confirm title, category, upload date, size, and project are displayed.

Expected: exactly one document and activity record are created; the permanent file name is a GUID and is outside `wwwroot`.

## Reject Invalid or Unsafe Files

1. Attempt an unsupported extension or MIME type.
2. Attempt a file larger than 25 MB.
3. With the local scanner unavailable, failing, timed out, or infected, attempt a valid file.

Expected: each result is clearly rejected, no document metadata is retained, and no permanent file remains.

## Authorized Lists and Search

1. Seed or upload documents owned by, shared with, or associated with multiple users/projects.
2. Log in as an Employee who is not a project member.
3. Open My Documents, project views, and search.

Expected: unauthorized documents and direct project/document references do not appear or are denied.

## Preview and Download

1. Open an authorized PDF or PNG in preview.
2. Download the same document.
3. Open direct preview/download URLs for an unauthorized document.

Expected: preview loads within 3 seconds for the training dataset; downloads require authorization; unsupported preview types offer download.

## Edit, Replace, Share, and Delete

1. As the owner, edit metadata and replace the file.
2. Share it with a named user or team; verify in-app notification and Shared with Me.
3. Attempt edit/delete as an unauthorized user.
4. As the owner or permitted Project Manager, confirm permanent deletion.

Expected: replacement and deletion remove or update the correct files and metadata; denied actions fail closed; deletion leaves no retrievable file or searchable metadata.

## Performance Checks

- Load a list containing 500 documents and verify it completes within 2 seconds.
- Search title, description, tag, uploader, or project and verify authorized results complete within 2 seconds.
- Preview a browser-supported document and verify it completes within 3 seconds.

## Automated Test Targets

Use the planned test projects to verify:

- Successful upload and all rollback paths
- Scanner unavailable/fail/timeout/infected behavior
- Owner, project-member, Project Manager, shared-user, and Administrator authorization
- Direct-ID IDOR denial
- Replacement/deletion/share behavior
- Search excludes unauthorized documents
- Page loading and validation/error states
