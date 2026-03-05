# Track Specification: Client-Side Excel Conversion and DTO Upload

## Overview
This track involves refactoring the Excel import process to move the parsing logic from the C# backend to the React frontend. Using the `exceljs` library, the client will convert the uploaded file into a DTO structure (JSON) and send it to a refactored `ProfilesController` endpoint.

## Functional Requirements
1.  **Frontend (React):**
    -   Integrate `exceljs` to parse `.xlsx` files.
    -   Convert parsed data into a collection of `ProfileExcelDto` objects.
    -   Implement client-side validation to ensure the data structure (Id, Name, Description, ProfileId) is correct before transmission.
    -   Update `FileUpload.tsx` to send the JSON DTOs to the backend instead of the raw file.

2.  **Backend (ASP.NET Core):**
    -   Refactor `ProfilesController.Upload` to accept `IEnumerable<ProfileExcelDto>` instead of `IFormFile`.
    -   Remove dependency on `ClosedXML` in the `Upload` logic of `ExcelService` (or refactor `ExcelService` to support DTO-based flows).
    -   Maintain server-side validation for the incoming DTOs to ensure data integrity.
    -   Update existing tests to reflect the change in the `Upload` method signature.

3.  **Cross-Cutting:**
    -   Maintain the current data mapping logic using `AutoMapper` on the server.
    -   Ensure the database persistence via `UnitOfWork` remains functional.

## Non-Functional Requirements
-   **Performance:** Bulk uploading DTOs should be as efficient as the previous file-based approach.
-   **Reliability:** Both client-side and server-side validation must be robust to prevent corrupt data from reaching the database.

## Acceptance Criteria
- [ ] User can select an Excel file in the UI.
- [ ] Client successfully parses the file using `exceljs`.
- [ ] Valid data is sent to the server as a JSON payload.
- [ ] Server successfully maps and persists the profiles to the database.
- [ ] Existing functionality for downloading profiles remains unaffected.
- [ ] All unit and integration tests pass after refactoring.

## Out of Scope
-   Implementing a full data preview/edit UI before upload (unless requested as a separate track).
-   Supporting file formats other than `.xlsx`.
