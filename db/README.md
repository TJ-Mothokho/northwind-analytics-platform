# Database

## Initialize the database

Create a repository-root `.env` file with the SQL Server ODBC connection string:

```dotenv
NORTHWIND_CONNECTION_STRING="Driver={ODBC Driver 18 for SQL Server};Server=tcp:<server>.database.windows.net,1433;Database=NorthWindDb;Uid=<username>;Pwd=<password>;Encrypt=yes;TrustServerCertificate=no;Connection Timeout=30;"
```

Install the Python dependencies if they are not already available:

```powershell
python -m pip install pyodbc python-dotenv
```

The SQL Server ODBC driver named in the connection string must also be installed.

Run the setup script from the repository root:

```powershell
python db/scripts/setup_database.py
```

The script connects to `master` to create the configured database if needed. If
the database has no Northwind `dbo.Customers` table, it installs the schema and
sample data from `db/database/instnwnd (Azure SQL Database).sql`. It then runs
all migration scripts, followed by all `*.procedures.sql` scripts. The base
installation is skipped when the Northwind schema already exists, so rerunning
setup does not drop and recreate its tables or sample data. The migration and
procedure scripts are designed to be rerun.

## Northwind Entity-Relationship Diagram

```mermaid
erDiagram
    EMPLOYEES {
        int EmployeeID PK
        nvarchar_20 LastName
        nvarchar_10 FirstName
        nvarchar_30 Title
        nvarchar_25 TitleOfCourtesy
        datetime BirthDate
        datetime HireDate
        nvarchar_60 Address
        nvarchar_15 City
        nvarchar_15 Region
        nvarchar_10 PostalCode
        nvarchar_15 Country
        nvarchar_24 HomePhone
        nvarchar_4 Extension
        image Photo
        ntext Notes
        int ReportsTo FK
        nvarchar_255 PhotoPath
    }

    CATEGORIES {
        int CategoryID PK
        nvarchar_15 CategoryName
        ntext Description
        image Picture
    }

    CUSTOMERS {
        nchar_5 CustomerID PK
        nvarchar_40 CompanyName
        nvarchar_30 ContactName
        nvarchar_30 ContactTitle
        nvarchar_60 Address
        nvarchar_15 City
        nvarchar_15 Region
        nvarchar_10 PostalCode
        nvarchar_15 Country
        nvarchar_24 Phone
        nvarchar_24 Fax
    }

    SHIPPERS {
        int ShipperID PK
        nvarchar_40 CompanyName
        nvarchar_24 Phone
    }

    SUPPLIERS {
        int SupplierID PK
        nvarchar_40 CompanyName
        nvarchar_30 ContactName
        nvarchar_30 ContactTitle
        nvarchar_60 Address
        nvarchar_15 City
        nvarchar_15 Region
        nvarchar_10 PostalCode
        nvarchar_15 Country
        nvarchar_24 Phone
        nvarchar_24 Fax
        ntext HomePage
    }

    ORDERS {
        int OrderID PK
        nchar_5 CustomerID FK
        int EmployeeID FK
        datetime OrderDate
        datetime RequiredDate
        datetime ShippedDate
        int ShipVia FK
        money Freight
        nvarchar_40 ShipName
        nvarchar_60 ShipAddress
        nvarchar_15 ShipCity
        nvarchar_15 ShipRegion
        nvarchar_10 ShipPostalCode
        nvarchar_15 ShipCountry
    }

    PRODUCTS {
        int ProductID PK
        nvarchar_40 ProductName
        int SupplierID FK
        int CategoryID FK
        nvarchar_20 QuantityPerUnit
        money UnitPrice
        smallint UnitsInStock
        smallint UnitsOnOrder
        smallint ReorderLevel
        bit Discontinued
    }

    ORDER_DETAILS {
        int OrderID PK, FK
        int ProductID PK, FK
        money UnitPrice
        smallint Quantity
        real Discount
    }

    CUSTOMER_DEMOGRAPHICS {
        nchar_10 CustomerTypeID PK
        ntext CustomerDesc
    }

    CUSTOMER_CUSTOMER_DEMO {
        nchar_5 CustomerID PK, FK
        nchar_10 CustomerTypeID PK, FK
    }

    REGION {
        int RegionID PK
        nchar_50 RegionDescription
    }

    TERRITORIES {
        nvarchar_20 TerritoryID PK
        nchar_50 TerritoryDescription
        int RegionID FK
    }

    EMPLOYEE_TERRITORIES {
        int EmployeeID PK, FK
        nvarchar_20 TerritoryID PK, FK
    }

    EMPLOYEES o|--o{ EMPLOYEES : "ReportsTo"
    ORDERS o|--|| CUSTOMERS : "placed by"
    ORDERS o|--o| EMPLOYEES : "handled by"
    ORDERS o|--o| SHIPPERS : "shipped by"
    ORDER_DETAILS }o--|| ORDERS : "belongs to"
    ORDER_DETAILS }o--|| PRODUCTS : "references"
    PRODUCTS o|--o| SUPPLIERS : "supplied by"
    PRODUCTS o|--o| CATEGORIES : "categorized by"
    CUSTOMER_CUSTOMER_DEMO }o--|| CUSTOMERS : "has"
    CUSTOMER_CUSTOMER_DEMO }o--|| CUSTOMER_DEMOGRAPHICS : "has type"
    TERRITORIES }o--|| REGION : "belongs to"
    EMPLOYEE_TERRITORIES }o--|| EMPLOYEES : "assigned to"
    EMPLOYEE_TERRITORIES }o--|| TERRITORIES : "covers"
```
