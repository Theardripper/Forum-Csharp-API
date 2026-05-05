# CIS API - Innovation & Idea Management

This is the core backend service for the Innovation Management System, developed using **C#** and **.NET 9**. The API handles discussion topics, ideas, and voting logic, utilizing a hybrid data approach with **MySQL** for relational data and **MongoDB** for migrated/aggregated data.

## Tech Stack

*   **.NET 9** (ASP.NET Core)
*   **Entity Framework Core** (ORM)
*   **Dapper** (High-performance data mapping)
*   **MySQL** (Relational database)
*   **MongoDB** (Document database for migrated data)
*   **JWT Authentication** (Shared with UserApi)
*   **Swagger/OpenAPI** (Documentation)

## Getting Started

### Prerequisites

*   **.NET 9 SDK** installed on your machine (Debian/Linux, Windows, or macOS).
*   **MySQL Server** running locally or via Docker.
*   **JetBrains Rider** or **VS Code**.

### Local Setup

1.  **Clone the repository:**
    ```bash
    git clone git@gitlab.com:jala-university1/cohort-5/PT.CO.CSSD-232.GA.T1.26.M2/SB/projeto-capstone-grupo_3/capstone-csharp-api.git
    cd CisApi
    ```

2.  **Environment Configuration:**
    Create a `.env` file in the root of the `CisApi` project:
    ```env
    DefaultConnection=Server=localhost;Port=3306;Database=sd3;Uid=root;Pwd=your_password;
    Jwt__SecretKey=8f3k9sdf8s7df98s7df9s8df7s9df8s7df98sdf
    Jwt__Issuer=user-api
    Jwt__Audience=cis-api
    UserApiBaseUrl=http://localhost:8080
    
    ```

3.  **Restore and Build:**
    ```bash
    dotnet restore
    dotnet build
    ```

4.  **Run the API:**
    ```bash
    dotnet run
    ```

The API will be available at `http://localhost:5116` (or the port specified in `launchSettings.json`).

## Data Migration (MySQL to MongoDB)

This project includes a built-in migration layer to synchronize and aggregate data for performance or archival purposes.

To run the migration:

1.  **Switch to the migration branch:**
    ```bash
    git checkout migration
    ```

2.  **Verify Migration Settings:**
    Ensure your `.env` contains the MongoDB credentials:
    ```env
    MongoDBConnectionString=mongodb+srv://myguelljuan_db_user:12345@cluster0.ulelf5p.mongodb.net/?appName=Cluster0
    MongoDBDatabaseName=sd3
    ```

3.  **Execute the Migration:**
    Simply run the project while on this branch. The migration logic will trigger, moving data from MySQL to MongoDB and performing an integrity checksum:
    ```bash
    dotnet run
    ```

4.  **Validation:**
    Check the console output for the `[OK] Checksum OK` message, confirming that topics, ideas, and votes were migrated correctly.

## Authentication

This API validates **JWT Tokens** issued by the **UserApi** (Java).
*   Ensure both APIs share the same `Jwt__SecretKey`.
*   To test endpoints in Swagger, use the `Authorize` button and enter: `Bearer {your_token}`.

## API Documentation

Access the interactive Swagger UI at:
`http://localhost:5116/swagger/index.html`

---
Developed as part of the Jala University Capstone Project.

To more information acess the wiki:
https://gitlab.com/groups/jala-university1/cohort-5/PT.CO.CSSD-232.GA.T1.26.M2/SB/projeto-capstone-grupo_3/-/wikis/home
