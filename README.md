# Northwind Analytics Platform

An end-to-end data analytics project built on the **Northwind** sample database. It combines the work of a data analyst (SQL, data preparation, dashboards, insights) with the work of a software developer (a Web API, a custom dashboard, tests, and automation), all in one repository.

> **Status:** planning. The folder structure is in place and each part is marked "coming soon" until it is built.

## What this project will do

1. Restore the Northwind database in SQL Server and write SQL views for the key business metrics.
2. Clean, explore, and prepare the data with Python (pandas).
3. Build a Power BI dashboard (first deliverable).
4. Expose the data through an ASP.NET Core Web API.
5. Build my own custom dashboard on top of that API.
6. Add a machine learning component with ML.NET (scope to be decided, for example customer segmentation, product recommendations, or sales forecasting).

## Architecture

```
Northwind (SQL Server)
   |-- SQL views / stored procedures
   |-- pandas: cleaning, exploration, curated data
   |
   |-- Power BI (connects to the database / curated data)
   |-- ASP.NET Core Web API
   |       |-- Custom web dashboard
   |-- ML.NET (reads curated data, writes results back for the API)
```

## Repository structure

| Folder | Purpose |
|---|---|
| [`db/`](db) | Database setup notes and SQL scripts: restore instructions, KPI views, stored procedures. |
| [`etl/`](etl) | Python (pandas) notebooks and scripts for data quality checks, cleaning, exploration, and producing curated datasets. |
| [`api/`](api) | ASP.NET Core Web API that serves KPIs and curated data, with unit tests. |
| [`ml/`](ml) | ML.NET project for the predictive component (segmentation, recommendations, or forecasting). |
| [`dashboard-bi/`](dashboard-bi) | The Power BI report (`.pbix`), screenshots, and notes on the data model. |
| [`dashboard-web/`](dashboard-web) | My own custom dashboard that consumes the Web API. |
| [`docs/`](docs) | Business questions, architecture diagrams, findings, and design decisions. |

## Tech stack

- **Database:** Microsoft SQL Server (Developer or Express edition), SQL Server Management Studio or Azure Data Studio
- **Data preparation:** Python, pandas, Jupyter notebooks
- **Backend:** C#, ASP.NET Core Web API (Dapper or Entity Framework Core)
- **BI:** Power BI Desktop
- **Custom dashboard:** front-end framework to be decided (React or Blazor)
- **Machine learning:** ML.NET
- **Dev practices (planned):** unit tests, Docker Compose, GitHub Actions CI

## Dataset

This project uses the **Northwind** sample database from Microsoft, a fictional food trading company with customers, orders, products, suppliers, and employees.

- Download the setup script (`instnwnd.sql`): [Microsoft SQL Server samples, Northwind](https://github.com/microsoft/sql-server-samples/tree/master/samples/databases/northwind-pubs)

Northwind is small (a few hundred orders spanning 1996 to 1998), so findings here demonstrate method and approach rather than real-world conclusions.

## Roadmap

- [ ] Restore Northwind and write KPI views
- [ ] Define the business questions to answer
- [ ] Data exploration and preparation with pandas
- [ ] Power BI dashboard
- [ ] Web API with tests
- [ ] Custom web dashboard
- [ ] ML.NET component
- [ ] Docker, CI, and a deployed demo

## Author

Built as a portfolio project for data analyst and software development roles.
