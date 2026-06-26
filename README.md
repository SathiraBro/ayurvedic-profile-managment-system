# 🗄 Database Setup

The project includes SQL scripts required to create the initial database tables.

```
├── Patient.sql
└── Therapy.sql
```

## Step 1

Open **Microsoft SQL Server Management Studio (SSMS)** and connect to your SQL Server instance.

## Step 2

Create a new database (for example, `AyurvedicDB`).

```sql
CREATE DATABASE AyurvedicDB;
GO

USE AyurvedicDB;
GO
```

## Step 3

Run the SQL scripts located in the **Database** folder in the following order:

1. `Patient.sql`
2. `Therapy.sql`

These scripts will create the required database tables used by the application.

## Step 4

The **Queries** folder contains additional SQL queries used during development, including:

- Searching patients
- Updating patient records
- Deleting patient records
- Therapy-related queries
- Other utility and testing queries

These scripts are provided as references and are **not required** to set up the database.

---

## Configure the Connection String

Open `Database.cs` (or wherever your connection string is stored) and update it to match your SQL Server configuration.

Example:

```csharp
private string connectionString =
    @"Data Source=YOUR_SERVER;
      Initial Catalog=AyurvedicDB;
      Integrated Security=True;
      TrustServerCertificate=True";
```
