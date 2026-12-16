# Authorized Document Endpoint Contract

Document content is not exposed through `wwwroot` or a static-file route.

## Download

`GET /documents/{documentId}/download`

- Requires authentication.
- Returns `200` with an attachment `Content-Disposition` only when `DocumentService` authorizes the user.
- Returns `404` or `403` consistently for missing and unauthorized objects.
- Logs upload/download activity without logging protected content.

## Preview

`GET /documents/{documentId}/preview`

- Requires authentication.
- Returns `200` with a safe browser-supported content type for authorized PDF/image files.
- Returns `415` or a clear UI fallback for unsupported preview types.
- Sets download-only headers for types that must not be displayed inline.
- Returns the same not-found/denied behavior as download.

## HTTP and Blazor Constraints

- The endpoint must not accept a user-supplied storage path.
- It resolves only an integer `DocumentId`, then obtains the portable storage path from authorized service logic.
- The endpoint streams asynchronously and does not copy file content into Razor markup.
- Content-Disposition and content types are bounded and derived from validated metadata/allowlists.

