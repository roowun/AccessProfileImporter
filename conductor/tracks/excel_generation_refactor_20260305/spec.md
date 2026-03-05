# Track Specification: Client-Side Excel Generation and Backend Cleanup

## Overview
This track involves moving the Excel file generation logic from the C# backend to the React frontend. The backend will be refactored to provide a JSON payload of profiles, and the client will use the `exceljs` library to generate and download the `.xlsx` file. Once the transition is complete, all server-side Excel processing code and dependencies will be removed.

## Functional Requirements
1.  **Frontend (React):**
    -   Update `DownloadDashboard.tsx` to fetch profiles as a JSON array (`IEnumerable<ProfileExcelDto>`) instead of a file blob.
    -   Use the `exceljs` library to convert the JSON data into a formatted `.xlsx` file.
    -   Implement a loading spinner during the generation process and a success notification once the download starts.
    -   Maintain the current column structure: Id, Name, Description, ProfileId.

2.  **Backend (ASP.NET Core):**
    -   Refactor `ProfilesController.Download` to return `IEnumerable<ProfileExcelDto>` as JSON.
    -   Ensure the mapping from `Models.Profile` to `ProfileExcelDto` is correctly handled by `AutoMapper`.
    -   Update existing tests to reflect the change in the `Download` method's return type.

3.  **Cleanup & Refactoring:**
    -   Delete `ExcelService.cs` and `IExcelService.cs`.
    -   Remove the `ClosedXML` NuGet package from the `AccessProfileImporter.Api` project.
    -   Clean up any remaining references to server-side Excel processing in the backend.

## Non-Functional Requirements
-   **Performance:** Client-side generation should be fast for the expected data volumes.
-   **Code Quality:** Ensure all related tests are updated and passing.

## Acceptance Criteria
- [ ] User can click the 'Download' button in the UI.
- [ ] UI displays a loading state while fetching and generating the file.
- [ ] An `.xlsx` file is successfully generated in the browser and downloaded.
- [ ] The downloaded file contains all current profiles with the correct columns.
- [ ] The `ExcelService` and `ClosedXML` dependency are removed from the backend.
- [ ] All unit and integration tests are passing.

## Out of Scope
-   Adding new data fields to the export.
-   Supporting multiple export formats other than `.xlsx`.
