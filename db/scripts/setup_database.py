"""Create and initialize the Northwind database from the repository SQL scripts."""

from __future__ import annotations

from contextlib import closing
import os
import re
import sys
from pathlib import Path

import pyodbc
from dotenv import load_dotenv


ROOT = Path(__file__).resolve().parents[2]
DATABASE_SCRIPT = ROOT / "db" / "database" / "instnwnd (Azure SQL Database).sql"
MIGRATIONS_DIR = ROOT / "db" / "migrations"
PROCEDURES_DIR = ROOT / "db" / "stored-procedures"
GO_PATTERN = re.compile(r"^\s*GO(?:\s+(\d+))?\s*(?:--.*)?$", re.IGNORECASE)
DATABASE_KEYS = {"database", "initial catalog"}


def _connection_parts(connection_string: str) -> list[str]:
    """Split an ODBC connection string on semicolons outside braced values."""
    parts: list[str] = []
    start = 0
    in_braces = False
    index = 0

    while index < len(connection_string):
        char = connection_string[index]
        if char == "{":
            in_braces = True
        elif char == "}" and in_braces:
            if index + 1 < len(connection_string) and connection_string[index + 1] == "}":
                index += 1
            else:
                in_braces = False
        elif char == ";" and not in_braces:
            parts.append(connection_string[start:index].strip())
            start = index + 1
        index += 1

    parts.append(connection_string[start:].strip())
    return [part for part in parts if part]


def _connection_value(value: str) -> str:
    value = value.strip()
    if value.startswith("{") and value.endswith("}"):
        return value[1:-1].replace("}}", "}")
    return value


def _database_settings(connection_string: str) -> tuple[str, str]:
    parts = _connection_parts(connection_string)
    database_name: str | None = None
    master_parts: list[str] = []

    for part in parts:
        key, separator, value = part.partition("=")
        if not separator:
            master_parts.append(part)
            continue

        if key.strip().lower() in DATABASE_KEYS:
            if database_name is None:
                database_name = _connection_value(value)
                master_parts.append("Database=master")
            continue

        master_parts.append(part)

    if not database_name:
        raise ValueError(
            "NORTHWIND_CONNECTION_STRING must include Database or Initial Catalog."
        )

    return database_name, ";".join(master_parts)


def _run_sql_file(cursor: pyodbc.Cursor, path: Path) -> None:
    text = path.read_text(encoding="utf-8-sig")
    batch: list[str] = []
    batch_number = 0

    def execute_batch(lines: list[str], repeat: int = 1) -> None:
        nonlocal batch_number
        sql = "\n".join(lines).strip()
        if not sql:
            return

        batch_number += 1
        try:
            for _ in range(repeat):
                cursor.execute(sql)
                while cursor.nextset():
                    pass
        except pyodbc.Error:
            print(
                f"Failed in batch {batch_number} of {path.relative_to(ROOT)}.",
                file=sys.stderr,
            )
            raise

    for line in text.splitlines():
        go_match = GO_PATTERN.match(line)
        if go_match:
            execute_batch(batch, int(go_match.group(1) or "1"))
            batch.clear()
        else:
            batch.append(line)

    execute_batch(batch)


def _ensure_database(master_connection_string: str, database_name: str) -> None:
    escaped_name = database_name.replace("]", "]]")
    escaped_literal = database_name.replace("'", "''")
    create_statement = f"CREATE DATABASE [{escaped_name}]"
    escaped_statement = create_statement.replace("'", "''")
    sql = f"""
IF DB_ID(N'{escaped_literal}') IS NULL
BEGIN
    BEGIN TRY
        EXEC(N'{escaped_statement}');
    END TRY
    BEGIN CATCH
        IF DB_ID(N'{escaped_literal}') IS NULL
            THROW;
    END CATCH;
END
"""

    with closing(pyodbc.connect(master_connection_string, autocommit=True)) as connection:
        cursor = connection.cursor()
        cursor.execute(sql)
        cursor.close()


def main() -> None:
    load_dotenv(ROOT / ".env")
    connection_string = os.getenv("NORTHWIND_CONNECTION_STRING")
    if not connection_string:
        raise RuntimeError(
            "NORTHWIND_CONNECTION_STRING is missing. Set it in the repository-root .env file."
        )

    database_name, master_connection_string = _database_settings(connection_string)
    print(f"Ensuring database '{database_name}' exists...")
    _ensure_database(master_connection_string, database_name)

    # Check whether the schema is already present before running the non-idempotent
    # Northwind installation script; never rerun it against an existing database.
    with closing(pyodbc.connect(connection_string, autocommit=True)) as connection:
        cursor = connection.cursor()
        cursor.execute(
            "SELECT CASE WHEN OBJECT_ID(N'dbo.Customers', N'U') IS NULL THEN 0 ELSE 1 END"
        )
        schema_exists = bool(cursor.fetchone()[0])

        if not schema_exists:
            print("Installing the Northwind base schema and sample data...")
            _run_sql_file(cursor, DATABASE_SCRIPT)
        else:
            print("Northwind base schema already exists; skipping its installation script.")

        migration_files = sorted(MIGRATIONS_DIR.glob("*.sql"))
        print(f"Running {len(migration_files)} migration(s)...")
        for path in migration_files:
            print(f"  {path.name}")
            _run_sql_file(cursor, path)

        procedure_files = sorted(PROCEDURES_DIR.glob("*.procedures.sql"))
        print(f"Creating or updating {len(procedure_files)} stored-procedure script(s)...")
        for path in procedure_files:
            print(f"  {path.name}")
            _run_sql_file(cursor, path)

        cursor.close()

    print("Database setup completed successfully.")


if __name__ == "__main__":
    main()
