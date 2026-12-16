# ETL / Data Preparation

## Project overview

This Python project is the independent data and analytics workspace for
Northwind Analysis. It will retrieve data directly from the Northwind SQL
Server database, preserve original extracts, and support later preprocessing,
analysis, market basket, and forecasting work. It is not part of the
application/API runtime and does not call the application API.

## Architecture

- `data/raw/` holds original database extracts. Treat these files as immutable;
  write transformed results to a separate location.
- `data/processed/` holds cleaned and transformed datasets.
- `data/external/` holds supplementary datasets from outside the database.
- `notebooks/` is for exploratory and documented interactive work. The initial
  database-access workspace is `00_data_access.ipynb`.
- `src/northwind/data/` is reserved for data access and extraction code.
- `src/northwind/preprocessing/` is reserved for cleaning and transformation.
- `src/northwind/analysis/` is reserved for exploratory analysis.
- `src/northwind/market_basket/` is reserved for association-rule analysis.
- `src/northwind/forecasting/` is reserved for forecasting experiments.
- `sql/` contains SQL scripts and query notes maintained independently of the
  application.

These are project boundaries, not claims that the corresponding features are
already implemented.

## Environment setup (Windows PowerShell)

Run these commands from the repository root:

```powershell
Set-Location .\etl
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install --upgrade pip
pip install -e .
Copy-Item .env.example .env
```

Edit `.env` with settings for your local SQL Server. Keep real credentials in
`.env` only; it is excluded from Git. To launch the notebook environment:

```powershell
jupyter lab
```

The editable install makes the `northwind` package under `src/` importable
without moving source files into the project root.

## Database configuration

Set `DB_DRIVER`, `DB_SERVER`, and `DB_DATABASE` in `.env`. For Windows
integrated authentication, keep `DB_TRUSTED_CONNECTION=yes` and leave the
username and password empty. For SQL Server authentication, set trusted
connection to `no` and provide local credentials in `.env`. Encryption and
certificate behavior are configured by `DB_ENCRYPT` and
`DB_TRUST_SERVER_CERTIFICATE`.

The Microsoft ODBC Driver for SQL Server must be installed separately on the
machine. Installing Python's `pyodbc` package does not install this
system-level driver. The initial workspace in
[`notebooks/00_data_access.ipynb`](notebooks/00_data_access.ipynb) contains
incremental connection and query examples; a live database is not needed to
set up the Python project.

## Development workflow

Keep source code in `src/northwind/` and use notebooks for exploration rather
than as the only home for reusable logic. Save unchanged database extracts in
`data/raw/`; do not overwrite or clean raw files in place. Save cleaned or
derived outputs in `data/processed/`, and keep third-party inputs in
`data/external/`. These data directories are ignored by Git except for their
`.gitkeep` markers. Store reusable SQL scripts in `sql/`.

## Planned development

Future work may add data extraction, data preprocessing, exploratory data
analysis, market basket analysis, weekly sales forecasting, and further machine
learning experiments. These capabilities are planned and are not implemented
by this project initialization.
