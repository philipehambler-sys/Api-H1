-- Script equivalente ao que o EF Core gera (SQLite).
CREATE TABLE IF NOT EXISTS "Teacher" (
    "Id"           INTEGER NOT NULL CONSTRAINT "PK_Teacher" PRIMARY KEY AUTOINCREMENT,
    "Name"         TEXT    NOT NULL,
    "Email"        TEXT    NOT NULL,
    "UrlLattes"    TEXT    NULL,
    "DataAdmissao" TEXT    NOT NULL
);
