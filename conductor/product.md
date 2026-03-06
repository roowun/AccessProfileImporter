# Initial Concept

a c# web app that has a simple UI allowing for uploading and downloading of an excel file. The Excel file should map to a dto with the structure:
- Column A: Id
- Column B: Name
- Column C: Description
- Column D: ProfileId

This should map to a data model using AutoMapper and then using a unitofwork pattern should read and write to the database using entity frameword

# Product Guide: AccessProfileImporter

## Overview
AccessProfileImporter is a specialized C# web application designed for technical users and developers to efficiently manage data through Excel file operations. The application provides a streamlined interface for uploading, processing, and downloading Excel data, mapping it to a structured data model, and persisting it to a database using industry-standard .NET patterns.

## Target Audience
- **Technical Users/Developers:** Primary users responsible for technical data profile management and bulk data operations.

## Core Features
### 1. Excel File Operations
- **Upload:** Upload Excel files (.xlsx) containing structured data. The system automatically determines whether to add a new record or update an existing one based on the database ID.
- **Download:** Download data from the system into an Excel file.
- **Validation:** Basic validation of columns (Id, Name, Description, ProfileId) during the upload process.

### 2. Data Mapping and Persistence
- **AutoMapper:** Seamless mapping between Excel DTOs and internal Data Models.
- **Unit of Work Pattern:** Encapsulated data access and transaction management.
- **Entity Framework Core:** Object-Relational Mapping (ORM) targeting SQL Server (LocalDB/Express).

### 3. User Interface
- **Standard Business UI:** A clean, familiar dashboard-style interface focused on efficiency and clarity for professional use.
- [x] **Status:** Core import and export functionality is implemented and verified.

## Technical Architecture (High-Level)
- **Framework:** ASP.NET Core (Latest)
- **ORM:** Entity Framework Core
- **Database:** SQL Server
- **Excel Library:** exceljs (Client-side parsing and generation)
- **Mapper:** AutoMapper
- **Patterns:** Unit of Work, Repository (implied by UoW)
