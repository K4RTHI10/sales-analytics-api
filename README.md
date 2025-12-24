# Sales Analytics API

## Overview

This project ingests large CSV-based historical sales data into a normalized PostgreSQL database and exposes RESTful APIs for revenue analytics.  
It is designed to efficiently handle large datasets, prevent duplicate records during re-imports, and support on-demand data refresh with logging and error handling.

---

## Tech Stack

### Runtime & Framework

- **.NET SDK:** `net10.0`

### Database

- **PostgreSQL**

---

## Packages Used

| Package                               | Version | Purpose                                                   |
| ------------------------------------- | ------- | --------------------------------------------------------- |
| CsvHelper                             | 33.1.0  | Streaming-based CSV parsing for large files               |
| Microsoft.EntityFrameworkCore         | 10.0.1  | ORM for database access and LINQ-based querying           |
| Microsoft.EntityFrameworkCore.Design  | 10.0.1  | Design-time tooling for EF Core (migrations, scaffolding) |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.0  | PostgreSQL provider for Entity Framework Core             |
| Microsoft.AspNetCore.OpenApi          | 10.0.1  | OpenAPI metadata support used by Swagger tooling          |
| Swashbuckle.AspNetCore                | 10.1.0  | Swagger UI for API exploration and testing                |

### Package Usages

- **CsvHelper** streams CSV files row-by-row, preventing high memory usage even with large datasets.
- **Entity Framework Core** provides a clean abstraction for database access with async support and batching.
- **Npgsql EF Core Provider** enables native PostgreSQL integration and optimized query execution.
- **EF Core Design** is included only for development-time tooling and excluded from runtime deployment.
- **OpenAPI & Swashbuckle** enable automatic API documentation and interactive testing via Swagger UI.

---

## Database Design

The database schema is fully normalized to ensure data integrity and avoid duplication.

### Tables

- **tbl_customer** – Customer master data
- **tbl_product** – Product master data
- **tbl_region** – Region master data
- **tbl_transaction_order_header** – Order-level information
- **tbl_transaction_order_detail** – Line-item level sales data
- **tbl_log_data_refresh** – Data refresh execution logs

### Key Design Decisions

- Master data is separated from transactional data.
- Business keys (`customer_code`, `product_code`, `order_code`) are enforced as unique.
- Foreign keys enforce referential integrity.
- Indexes on date and foreign key columns optimize analytics queries.

Refer to **`Documents/Schema.png`** for the ER diagram.

---

## System Flow

1. A CSV file containing sales data is imported via the API.
2. The CSV is streamed row-by-row to avoid loading the entire file into memory.
3. Master data (Customer, Product, Region) is loaded in memory and inserted only if it does not already exist.
4. Order headers are created once per unique order code.
5. Order details are inserted in configurable batches while preventing duplicates.
6. Each import execution is logged with status, timestamps, and record count.
7. Analytics APIs query the normalized tables to calculate revenue metrics.

---

## CSV Data Loading

- CSV files are streamed using CsvHelper.
- Master data is loaded using in-memory dictionaries to avoid repeated database lookups.
- Transaction records are inserted in batches to minimize database round-trips.
- Invalid records (e.g., incorrect date formats) are skipped with warning logs.
- Duplicate data is prevented using application-level checks.

---

## Data Refresh Mechanism

- Data refresh is triggered on demand via an API.
- Data is appended safely while managing duplicates.
- Each refresh execution is logged with:
  - Start time
  - Completion time
  - Status (SUCCESS / FAILED)
  - Records processed
  - Error message (if any)

---

## Revenue Calculation Logic

**Revenue =**  
(quantity × unit_price) − (quantity × unit_price × discount / 100) + shipping_cost

All calculations are filtered using the order date.

---

## REST APIs

### CSV Import API

**Endpoint**

- POST /api/data/import-data

**Query Parameters**
| Parameter | Type | Description |
|-----------|--------|--------------------------------------|
| filePath | string | Path to the CSV file |
| batchSize | int | Number of records per batch insert |

**Sample Request**

- POST /api/data/import-data?filePath=Data%2FCsvFile%2FSalesData.csv&batchSize=5000

**Response**

- 200 OK – Import completed successfully

---

### Analytics APIs

**Endpoints**
| Method | Route | Description |
|--------|--------------------------------------|---------------------|
| GET | /api/analytics/revenue/total | Total revenue |
| GET | /api/analytics/revenue/by-product | Revenue by product |
| GET | /api/analytics/revenue/by-category | Revenue by category |
| GET | /api/analytics/revenue/by-region | Revenue by region |

**Query Parameters**
| Parameter | Type | Description |
|---------- |------|-------------------------|
| fromDate | date | Start date (MM-DD-YYYY) |
| toDate | date | End date (MM-DD-YYYY) |

**Sample Request**

- GET /api/analytics/revenue/total?fromDate=2023-01-01&toDate=2024-12-31

**Sample Response**
``json
{
"fromDate": "2021-01-01T00:00:00Z",
"toDate": "2025-01-01T00:00:00Z",
"totalRevenue": 125430.75
}

---

### Setup Instructions

**Prerequisites**

- NET SDK (net10.0)
- PostgreSQL

**Steps**

1. Clone the repository
2. Create a PostgreSQL database
3. Run the schema script in DataBase/Schema.sql
4. Update the connection string in appsettings.json
5. Run the Web API project

---

### Performance Considerations

1. Streaming CSV processing keeps memory usage low
2. Batch inserts reduce database round-trips
3. In-memory loading prevents repeated DB lookups
4. Indexes optimize analytics queries
5. Constraints ensure data correctness

---

### Notes

- All timestamps are stored in UTC
- Re-importing data does not create duplicates

---
