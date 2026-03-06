# Implementation Plan: Add or Update on Import

## Phase 1: Backend Add/Update Logic [checkpoint: efeeb1d]
- [x] Task: Update the `IUnitOfWork` and `IRepository` interfaces (or specific profile repository) if needed to support efficient bulk updates or existence checks. 3342396
- [x] Task: Refactor `ProfilesController.Upload` to separate incoming DTOs into "new" (no ID or ID not in DB) and "existing" (ID matches DB). 35e1269
- [x] Task: Implement logic to update existing database records with the values from the corresponding "existing" DTOs. 35e1269
- [x] Task: Modify the `Upload` endpoint's return object to include both `addedCount` and `updatedCount`. 35e1269
- [x] Task: Write failing unit tests for the `Upload` endpoint covering pure add, pure update, and mixed scenarios (TDD - Red Phase). 3342396
- [x] Task: Implement the refactored logic and ensure all unit tests pass (TDD - Green Phase). 35e1269
- [x] Task: Conductor - User Manual Verification 'Phase 1: Backend Add/Update Logic' (Protocol in workflow.md) efeeb1d

## Phase 2: Frontend UI Updates [checkpoint: 03bfefb]
- [x] Task: Update the API response interface/type in the frontend to expect `addedCount` and `updatedCount` instead of just `count`. 57a396a
- [x] Task: Modify `FileUpload.tsx` to handle the new response format and construct a detailed success message. 01da4e7
- [x] Task: Write failing unit tests for the `FileUpload` component simulating the new Add/Update response (TDD - Red Phase). 57a396a
- [x] Task: Implement the UI changes and ensure component tests pass (TDD - Green Phase). 01da4e7
- [x] Task: Conductor - User Manual Verification 'Phase 2: Frontend UI Updates' (Protocol in workflow.md) 03bfefb

## Phase 3: Integration and End-to-End Testing [checkpoint: 17aa8cb]
- [x] Task: Update existing integration tests (e.g., in `IntegrationTests.cs`) to reflect the new API response and verify the Add/Update behavior against an in-memory database. f6ffe47
- [x] Task: Conductor - User Manual Verification 'Phase 3: Integration and End-to-End Testing' (Protocol in workflow.md) 17aa8cb
