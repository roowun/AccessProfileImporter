# Track Specification: Add or Update on Import

## Overview
This track enhances the Excel import functionality. When importing data, the system will now compare the imported records against existing records in the database. It will use the database `Id` field as the matching criterion. If a match is found, the existing record will be overwritten with the imported data. If no match is found, a new record will be added. The UI will provide a detailed breakdown of how many records were added and how many were updated.

## Functional Requirements
1.  **Backend (ASP.NET Core):**
    -   Update the `ProfilesController.Upload` logic (or the underlying service/repository).
    -   For each imported `ProfileExcelDto`, check if a `Profile` with the same `Id` already exists in the database.
    -   If an `Id` match is found: Update the existing `Profile`'s `Name`, `Description`, and `ProfileId` with the DTO's values.
    -   If no `Id` match is found (or `Id` is null/0): Add the DTO as a new `Profile`.
    -   Modify the API response to return the specific count of records added and records updated (e.g., `{ added: X, updated: Y, message: "..." }`).

2.  **Frontend (React):**
    -   Update `FileUpload.tsx` to handle the new API response structure.
    -   Modify the success notification to display the breakdown (e.g., "Successfully uploaded! Added: 5, Updated: 2").
    -   Ensure the client-side DTO parser correctly includes the `Id` field if it exists in the Excel file.

3.  **Data Integrity:**
    -   Ensure Entity Framework correctly tracks and updates modified entities without throwing identity conflict errors.
    -   Handle potential edge cases where an imported `Id` exists but doesn't map to a real record (should it add or fail? Default assumption: add as new, or ignore the ID and add as new).

## Non-Functional Requirements
-   **Performance:** The check for existing records should be optimized (e.g., fetching all relevant IDs in a single query rather than iterating and querying one by one).
-   **Testing:** New unit and integration tests must cover the "update" scenario and the "add + update" mixed scenario.

## Acceptance Criteria
- [ ] User uploads an Excel file with a mix of existing IDs and new/blank IDs.
- [ ] The backend correctly identifies existing IDs and updates their properties.
- [ ] The backend correctly identifies new records and adds them.
- [ ] The API responds with the accurate count of added and updated records.
- [ ] The React UI displays the correct "added" and "updated" counts to the user.
- [ ] All unit and integration tests pass, including new tests for the update logic.

## Out of Scope
-   Deleting records that are in the database but not in the imported Excel file.
-   Matching records by string fields (e.g., Name or ProfileId) if the Database Id is missing.
