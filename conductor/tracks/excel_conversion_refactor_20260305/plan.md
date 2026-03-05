# Implementation Plan: Client-Side Excel Conversion and DTO Upload

## Phase 1: Frontend Setup and Library Integration [checkpoint: 970c6b5]
- [x] Task: Install `exceljs` library in the React project. 2bb5d8b
- [x] Task: Create a new utility function for Excel parsing using `exceljs` in the frontend. f2354d3
- [x] Task: Write unit tests for the Excel parsing utility function (TDD - Red Phase). f2354d3
- [x] Task: Implement the Excel parsing utility function (TDD - Green Phase). f2354d3
- [x] Task: Conductor - User Manual Verification 'Phase 1: Frontend Setup and Library Integration' (Protocol in workflow.md) 970c6b5

## Phase 2: Backend Refactoring for DTO-based Upload [checkpoint: ae35bac]
- [x] Task: Refactor `ProfilesController.Upload` to accept `IEnumerable<ProfileExcelDto>`. 13e4c3c
- [x] Task: Update the `ExcelService` if needed, or simply handle the DTO mapping in the Controller/Service as appropriate. 49d8a79
- [x] Task: Write failing unit tests for the refactored Controller/Service (TDD - Red Phase). 13e4c3c
- [x] Task: Implement the refactored logic and ensure tests pass (TDD - Green Phase). 13e4c3c
- [x] Task: Conductor - User Manual Verification 'Phase 2: Backend Refactoring for DTO-based Upload' (Protocol in workflow.md) ae35bac

## Phase 3: Frontend Implementation and Integration [checkpoint: c8b7513]
- [x] Task: Update `FileUpload.tsx` to use the new Excel parsing utility. 03f3cc9
- [x] Task: Implement client-side validation logic in the frontend. 03f3cc9
- [x] Task: Modify the upload request to send the JSON payload to the refactored endpoint. 03f3cc9
- [x] Task: Write failing unit tests for the updated `FileUpload` component (TDD - Red Phase). 03f3cc9
- [x] Task: Implement the component changes and ensure tests pass (TDD - Green Phase). 03f3cc9
- [x] Task: Conductor - User Manual Verification 'Phase 3: Frontend Implementation and Integration' (Protocol in workflow.md) c8b7513

## Phase 4: Final Integration Testing and Cleanup [checkpoint: 58eb045]
- [x] Task: Run full integration tests to verify the end-to-end flow from Excel file selection to database persistence. 04f320d
- [x] Task: Perform a final refactoring of any shared code between frontend and backend. 04f320d
- [x] Task: Update the project documentation (if any) to reflect the architectural change. 04f320d
- [x] Task: Conductor - User Manual Verification 'Phase 4: Final Integration Testing and Cleanup' (Protocol in workflow.md) 58eb045
