# Project Tracks

This file tracks all major tracks for the project. Each track has its own detailed plan in its respective folder.

---

- [x] **Track: Build core profile import and export functionality**
  *Link: [./tracks/core_profile_import_export_20260305/](./tracks/core_profile_import_export_20260305/)*


---

- [x] **Track: move the excel conversion out of the c# application into the web react application by using exceljs library to convert the imported file to the dto structure, and letting the ProfilesController receive a dto model instead of a file**
*Link: [./tracks/excel_conversion_refactor_20260305/](./tracks/excel_conversion_refactor_20260305/)*


---

- [x] **Track: Now do the same for the download, let the controller send the dto to the react app, and let the react app export to excel using ExcelJs. Clean up and remove the ExcelService files in the api project that should no longer be needed**
*Link: [./tracks/excel_generation_refactor_20260305/](./tracks/excel_generation_refactor_20260305/)*


---

- [ ] **Track: extend the upload method to compare the existing data in the database to the newly imported file and if the IDs match, update the record instead of adding**
*Link: [./tracks/import_add_update_20260305/](./tracks/import_add_update_20260305/)*
