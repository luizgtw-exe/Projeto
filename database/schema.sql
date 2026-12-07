-- Esquema de referência do SQLite. Em execução, EF Core cria o banco com EnsureCreated.
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS "Users" (
    "Id" TEXT NOT NULL PRIMARY KEY,
    "Name" TEXT NOT NULL CHECK (length("Name") BETWEEN 2 AND 100),
    "Email" TEXT NOT NULL COLLATE NOCASE,
    "PasswordHash" TEXT NOT NULL,
    "CreatedAt" TEXT NOT NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Users_Email" ON "Users" ("Email");

CREATE TABLE IF NOT EXISTS "Products" (
    "Id" TEXT NOT NULL PRIMARY KEY,
    "Name" TEXT NOT NULL CHECK (length("Name") BETWEEN 2 AND 120),
    "Sku" TEXT NOT NULL COLLATE NOCASE,
    "Description" TEXT NULL,
    "Price" NUMERIC NOT NULL CHECK ("Price" > 0),
    "Stock" INTEGER NOT NULL CHECK ("Stock" >= 0),
    "CreatedAt" TEXT NOT NULL,
    "UpdatedAt" TEXT NOT NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Products_Sku" ON "Products" ("Sku");

CREATE TABLE IF NOT EXISTS "Orders" (
    "Id" TEXT NOT NULL PRIMARY KEY,
    "UserId" TEXT NOT NULL,
    "Status" TEXT NOT NULL,
    "Total" NUMERIC NOT NULL CHECK ("Total" >= 0),
    "CreatedAt" TEXT NOT NULL,
    CONSTRAINT "FK_Orders_Users_UserId" FOREIGN KEY ("UserId")
        REFERENCES "Users" ("Id") ON DELETE RESTRICT
);
CREATE INDEX IF NOT EXISTS "IX_Orders_UserId_CreatedAt" ON "Orders" ("UserId", "CreatedAt");

CREATE TABLE IF NOT EXISTS "OrderItems" (
    "Id" TEXT NOT NULL PRIMARY KEY,
    "OrderId" TEXT NOT NULL,
    "ProductId" TEXT NOT NULL,
    "ProductName" TEXT NOT NULL,
    "Quantity" INTEGER NOT NULL CHECK ("Quantity" > 0),
    "UnitPrice" NUMERIC NOT NULL CHECK ("UnitPrice" > 0),
    CONSTRAINT "FK_OrderItems_Orders_OrderId" FOREIGN KEY ("OrderId")
        REFERENCES "Orders" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_OrderItems_Products_ProductId" FOREIGN KEY ("ProductId")
        REFERENCES "Products" ("Id") ON DELETE RESTRICT
);
CREATE INDEX IF NOT EXISTS "IX_OrderItems_OrderId" ON "OrderItems" ("OrderId");
