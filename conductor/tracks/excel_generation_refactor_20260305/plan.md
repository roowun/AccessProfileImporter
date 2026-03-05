# Implementation Plan: Client-Side Excel Generation and Backend Cleanup

## Phase 1: Backend Refactoring for JSON Export [checkpoint: 15b8612]
- [x] Task: Refactor `ProfilesController.Download` to return `IEnumerable<ProfileExcelDto>` as JSON. 63293c0
- [x] Task: Write failing unit tests for the refactored `Download` endpoint (TDD - Red Phase). 223c0d7
- [x] Task: Implement the refactored logic and ensure tests pass (TDD - Green Phase). 63293c0
- [x] Task: Conductor - User Manual Verification 'Phase 1: Backend Refactoring for JSON Export' (Protocol in workflow.md) 15b8612

## Phase 2: Frontend Implementation using ExcelJS [checkpoint: 846f0bc]
- [x] Task: Implement the client-side Excel generation utility using `exceljs` in `DownloadDashboard.tsx` or a new utility. 706eb92
- [x] Task: Update the `DownloadDashboard.tsx` component to fetch JSON and trigger the export. b1e88f6
- [x] Task: Implement a loading spinner and success notification for the export process. b1e88f6
- [x] Task: Write failing unit tests for the updated `DownloadDashboard` component (TDD - Red Phase). 2f3aa44
- [x] Task: Implement the component changes and ensure tests pass (TDD - Green Phase). b1e88f6
- [x] Task: Conductor - User Manual Verification 'Phase 2: Frontend Implementation using ExcelJS' (Protocol in workflow.md) 846f0bc

## Phase 3: Cleanup and Dependency Removal [checkpoint: 20d1f20]
- [x] Task: Delete `ExcelService.cs` and `IExcelService.cs` from the backend project. dc46483
- [x] Task: Remove the `ClosedXML` NuGet package from the `AccessProfileImporter.Api.csproj`. dc46483
- [x] Task: Remove any remaining references to server-side Excel processing in the backend. dc46483
- [x] Task: Write unit tests to ensure the application still functions correctly without the deleted services (TDD - Red Phase). 6bd7d91
- [x] Task: Implement any remaining cleanup and ensure all tests pass (TDD - Green Phase). dc46483
- [x] Task: Conductor - User Manual Verification 'Phase 3: Cleanup and Dependency Removal' (Protocol in workflow.md) 20d1f20

## Phase 4: Final Integration Testing [checkpoint: aa4b84e]
- [x] Task: Run full integration tests to verify the end-to-end flow from database to Excel file download. dc46483
- [x] Task: Perform a final refactoring of shared DTO definitions between frontend and backend. dc46483
- [x] Task: Conductor - User Manual Verification 'Phase 4: Final Integration Testing' (Protocol in workflow.md) aa4b84e
