using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Webshop.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261220192653_UseGuidIds : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            ALTER TABLE "Categories" ADD COLUMN "GuidId" uuid NOT NULL DEFAULT gen_random_uuid();
            ALTER TABLE "Users" ADD COLUMN "GuidId" uuid NOT NULL DEFAULT gen_random_uuid();
            ALTER TABLE "Products" ADD COLUMN "GuidId" uuid NOT NULL DEFAULT gen_random_uuid();
            ALTER TABLE "Orders" ADD COLUMN "GuidId" uuid NOT NULL DEFAULT gen_random_uuid();
            ALTER TABLE "OrderItems" ADD COLUMN "GuidId" uuid NOT NULL DEFAULT gen_random_uuid();
            ALTER TABLE "StockReservations" ADD COLUMN "GuidId" uuid NOT NULL DEFAULT gen_random_uuid();

            ALTER TABLE "Products" ADD COLUMN "GuidCategoryId" uuid;
            ALTER TABLE "Orders" ADD COLUMN "GuidUserId" uuid;
            ALTER TABLE "OrderItems" ADD COLUMN "GuidOrderId" uuid;
            ALTER TABLE "OrderItems" ADD COLUMN "GuidProductId" uuid;
            ALTER TABLE "StockReservations" ADD COLUMN "GuidOrderId" uuid;
            ALTER TABLE "StockReservations" ADD COLUMN "GuidProductId" uuid;

            UPDATE "Products" p
            SET "GuidCategoryId" = c."GuidId"
            FROM "Categories" c
            WHERE p."CategoryId" = c."Id";
            UPDATE "Orders" o
            SET "GuidUserId" = u."GuidId"
            FROM "Users" u
            WHERE o."UserId" = u."Id";
            UPDATE "OrderItems" oi
            SET "GuidOrderId" = o."GuidId"
            FROM "Orders" o
            WHERE oi."OrderId" = o."Id";
            UPDATE "OrderItems" oi
            SET "GuidProductId" = p."GuidId"
            FROM "Products" p
            WHERE oi."ProductId" = p."Id";
            UPDATE "StockReservations" sr
            SET "GuidOrderId" = o."GuidId"
            FROM "Orders" o
            WHERE sr."OrderId" = o."Id";
            UPDATE "StockReservations" sr
            SET "GuidProductId" = p."GuidId"
            FROM "Products" p
            WHERE sr."ProductId" = p."Id";

            ALTER TABLE "Products" ALTER COLUMN "GuidCategoryId" SET NOT NULL;
            ALTER TABLE "Orders" ALTER COLUMN "GuidUserId" SET NOT NULL;
            ALTER TABLE "OrderItems" ALTER COLUMN "GuidOrderId" SET NOT NULL;
            ALTER TABLE "OrderItems" ALTER COLUMN "GuidProductId" SET NOT NULL;
            ALTER TABLE "StockReservations" ALTER COLUMN "GuidOrderId" SET NOT NULL;
            ALTER TABLE "StockReservations" ALTER COLUMN "GuidProductId" SET NOT NULL;

            ALTER TABLE "Products" DROP CONSTRAINT "FK_Products_Categories_CategoryId";
            ALTER TABLE "Orders" DROP CONSTRAINT "FK_Orders_Users_UserId";
            ALTER TABLE "OrderItems" DROP CONSTRAINT "FK_OrderItems_Orders_OrderId";
            ALTER TABLE "OrderItems" DROP CONSTRAINT "FK_OrderItems_Products_ProductId";
            ALTER TABLE "StockReservations" DROP CONSTRAINT "FK_StockReservations_Orders_OrderId";
            ALTER TABLE "StockReservations" DROP CONSTRAINT "FK_StockReservations_Products_ProductId";

            ALTER TABLE "Products" DROP COLUMN "CategoryId";
            ALTER TABLE "Orders" DROP COLUMN "UserId";
            ALTER TABLE "OrderItems" DROP COLUMN "OrderId";
            ALTER TABLE "OrderItems" DROP COLUMN "ProductId";
            ALTER TABLE "StockReservations" DROP COLUMN "OrderId";
            ALTER TABLE "StockReservations" DROP COLUMN "ProductId";

            ALTER TABLE "Categories" DROP COLUMN "Id";
            ALTER TABLE "Categories" RENAME COLUMN "GuidId" TO "Id";
            ALTER TABLE "Users" DROP COLUMN "Id";
            ALTER TABLE "Users" RENAME COLUMN "GuidId" TO "Id";
            ALTER TABLE "Products" DROP COLUMN "Id";
            ALTER TABLE "Products" RENAME COLUMN "GuidId" TO "Id";
            ALTER TABLE "Orders" DROP COLUMN "Id";
            ALTER TABLE "Orders" RENAME COLUMN "GuidId" TO "Id";
            ALTER TABLE "OrderItems" DROP COLUMN "Id";
            ALTER TABLE "OrderItems" RENAME COLUMN "GuidId" TO "Id";
            ALTER TABLE "StockReservations" DROP COLUMN "Id";
            ALTER TABLE "StockReservations" RENAME COLUMN "GuidId" TO "Id";

            ALTER TABLE "Products" RENAME COLUMN "GuidCategoryId" TO "CategoryId";
            ALTER TABLE "Orders" RENAME COLUMN "GuidUserId" TO "UserId";
            ALTER TABLE "OrderItems" RENAME COLUMN "GuidOrderId" TO "OrderId";
            ALTER TABLE "OrderItems" RENAME COLUMN "GuidProductId" TO "ProductId";
            ALTER TABLE "StockReservations" RENAME COLUMN "GuidOrderId" TO "OrderId";
            ALTER TABLE "StockReservations" RENAME COLUMN "GuidProductId" TO "ProductId";

            ALTER TABLE "Categories" ADD CONSTRAINT "PK_Categories" PRIMARY KEY ("Id");
            ALTER TABLE "Users" ADD CONSTRAINT "PK_Users" PRIMARY KEY ("Id");
            ALTER TABLE "Products" ADD CONSTRAINT "PK_Products" PRIMARY KEY ("Id");
            ALTER TABLE "Orders" ADD CONSTRAINT "PK_Orders" PRIMARY KEY ("Id");
            ALTER TABLE "OrderItems" ADD CONSTRAINT "PK_OrderItems" PRIMARY KEY ("Id");
            ALTER TABLE "StockReservations" ADD CONSTRAINT "PK_StockReservations" PRIMARY KEY ("Id");

            ALTER TABLE "Products" ADD CONSTRAINT "FK_Products_Categories_CategoryId"
                FOREIGN KEY ("CategoryId") REFERENCES "Categories" ("Id") ON DELETE RESTRICT;
            ALTER TABLE "Orders" ADD CONSTRAINT "FK_Orders_Users_UserId"
                FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE;
            ALTER TABLE "OrderItems" ADD CONSTRAINT "FK_OrderItems_Orders_OrderId"
                FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE CASCADE;
            ALTER TABLE "OrderItems" ADD CONSTRAINT "FK_OrderItems_Products_ProductId"
                FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE RESTRICT;
            ALTER TABLE "StockReservations" ADD CONSTRAINT "FK_StockReservations_Orders_OrderId"
                FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE CASCADE;
            ALTER TABLE "StockReservations" ADD CONSTRAINT "FK_StockReservations_Products_ProductId"
                FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE RESTRICT;

            CREATE INDEX "IX_Products_CategoryId" ON "Products" ("CategoryId");
            CREATE INDEX "IX_Orders_UserId" ON "Orders" ("UserId");
            CREATE INDEX "IX_OrderItems_OrderId" ON "OrderItems" ("OrderId");
            CREATE INDEX "IX_OrderItems_ProductId" ON "OrderItems" ("ProductId");
            CREATE INDEX "IX_StockReservations_OrderId" ON "StockReservations" ("OrderId");
            CREATE INDEX "IX_StockReservations_ProductId" ON "StockReservations" ("ProductId");

            ALTER TABLE "ProcessedWebhookEvents"
                ALTER COLUMN "Id" TYPE character varying(255) USING "Id"::text;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            ALTER TABLE "Categories" ADD COLUMN "LegacyId" integer;
            ALTER TABLE "Users" ADD COLUMN "LegacyId" integer;
            ALTER TABLE "Products" ADD COLUMN "LegacyId" integer;
            ALTER TABLE "Orders" ADD COLUMN "LegacyId" integer;
            ALTER TABLE "OrderItems" ADD COLUMN "LegacyId" integer;
            ALTER TABLE "StockReservations" ADD COLUMN "LegacyId" integer;

            WITH mapped AS (
                SELECT "Id", row_number() OVER (ORDER BY "Id")::integer AS legacy_id
                FROM "Categories"
            )
            UPDATE "Categories" c SET "LegacyId" = mapped.legacy_id FROM mapped WHERE c."Id" = mapped."Id";
            WITH mapped AS (
                SELECT "Id", row_number() OVER (ORDER BY "Id")::integer AS legacy_id
                FROM "Users"
            )
            UPDATE "Users" u SET "LegacyId" = mapped.legacy_id FROM mapped WHERE u."Id" = mapped."Id";
            WITH mapped AS (
                SELECT "Id", row_number() OVER (ORDER BY "Id")::integer AS legacy_id
                FROM "Products"
            )
            UPDATE "Products" p SET "LegacyId" = mapped.legacy_id FROM mapped WHERE p."Id" = mapped."Id";
            WITH mapped AS (
                SELECT "Id", row_number() OVER (ORDER BY "Id")::integer AS legacy_id
                FROM "Orders"
            )
            UPDATE "Orders" o SET "LegacyId" = mapped.legacy_id FROM mapped WHERE o."Id" = mapped."Id";
            WITH mapped AS (
                SELECT "Id", row_number() OVER (ORDER BY "Id")::integer AS legacy_id
                FROM "OrderItems"
            )
            UPDATE "OrderItems" oi SET "LegacyId" = mapped.legacy_id FROM mapped WHERE oi."Id" = mapped."Id";
            WITH mapped AS (
                SELECT "Id", row_number() OVER (ORDER BY "Id")::integer AS legacy_id
                FROM "StockReservations"
            )
            UPDATE "StockReservations" sr SET "LegacyId" = mapped.legacy_id FROM mapped WHERE sr."Id" = mapped."Id";

            ALTER TABLE "Products" ADD COLUMN "LegacyCategoryId" integer;
            ALTER TABLE "Orders" ADD COLUMN "LegacyUserId" integer;
            ALTER TABLE "OrderItems" ADD COLUMN "LegacyOrderId" integer;
            ALTER TABLE "OrderItems" ADD COLUMN "LegacyProductId" integer;
            ALTER TABLE "StockReservations" ADD COLUMN "LegacyOrderId" integer;
            ALTER TABLE "StockReservations" ADD COLUMN "LegacyProductId" integer;

            UPDATE "Products" p SET "LegacyCategoryId" = c."LegacyId"
            FROM "Categories" c WHERE p."CategoryId" = c."Id";
            UPDATE "Orders" o SET "LegacyUserId" = u."LegacyId"
            FROM "Users" u WHERE o."UserId" = u."Id";
            UPDATE "OrderItems" oi SET "LegacyOrderId" = o."LegacyId"
            FROM "Orders" o WHERE oi."OrderId" = o."Id";
            UPDATE "OrderItems" oi SET "LegacyProductId" = p."LegacyId"
            FROM "Products" p WHERE oi."ProductId" = p."Id";
            UPDATE "StockReservations" sr SET "LegacyOrderId" = o."LegacyId"
            FROM "Orders" o WHERE sr."OrderId" = o."Id";
            UPDATE "StockReservations" sr SET "LegacyProductId" = p."LegacyId"
            FROM "Products" p WHERE sr."ProductId" = p."Id";

            ALTER TABLE "Products" ALTER COLUMN "LegacyCategoryId" SET NOT NULL;
            ALTER TABLE "Orders" ALTER COLUMN "LegacyUserId" SET NOT NULL;
            ALTER TABLE "OrderItems" ALTER COLUMN "LegacyOrderId" SET NOT NULL;
            ALTER TABLE "OrderItems" ALTER COLUMN "LegacyProductId" SET NOT NULL;
            ALTER TABLE "StockReservations" ALTER COLUMN "LegacyOrderId" SET NOT NULL;
            ALTER TABLE "StockReservations" ALTER COLUMN "LegacyProductId" SET NOT NULL;

            ALTER TABLE "Products" DROP CONSTRAINT "FK_Products_Categories_CategoryId";
            ALTER TABLE "Orders" DROP CONSTRAINT "FK_Orders_Users_UserId";
            ALTER TABLE "OrderItems" DROP CONSTRAINT "FK_OrderItems_Orders_OrderId";
            ALTER TABLE "OrderItems" DROP CONSTRAINT "FK_OrderItems_Products_ProductId";
            ALTER TABLE "StockReservations" DROP CONSTRAINT "FK_StockReservations_Orders_OrderId";
            ALTER TABLE "StockReservations" DROP CONSTRAINT "FK_StockReservations_Products_ProductId";

            ALTER TABLE "Products" DROP COLUMN "CategoryId";
            ALTER TABLE "Orders" DROP COLUMN "UserId";
            ALTER TABLE "OrderItems" DROP COLUMN "OrderId";
            ALTER TABLE "OrderItems" DROP COLUMN "ProductId";
            ALTER TABLE "StockReservations" DROP COLUMN "OrderId";
            ALTER TABLE "StockReservations" DROP COLUMN "ProductId";

            ALTER TABLE "Categories" DROP COLUMN "Id";
            ALTER TABLE "Categories" RENAME COLUMN "LegacyId" TO "Id";
            ALTER TABLE "Users" DROP COLUMN "Id";
            ALTER TABLE "Users" RENAME COLUMN "LegacyId" TO "Id";
            ALTER TABLE "Products" DROP COLUMN "Id";
            ALTER TABLE "Products" RENAME COLUMN "LegacyId" TO "Id";
            ALTER TABLE "Orders" DROP COLUMN "Id";
            ALTER TABLE "Orders" RENAME COLUMN "LegacyId" TO "Id";
            ALTER TABLE "OrderItems" DROP COLUMN "Id";
            ALTER TABLE "OrderItems" RENAME COLUMN "LegacyId" TO "Id";
            ALTER TABLE "StockReservations" DROP COLUMN "Id";
            ALTER TABLE "StockReservations" RENAME COLUMN "LegacyId" TO "Id";

            ALTER TABLE "Products" RENAME COLUMN "LegacyCategoryId" TO "CategoryId";
            ALTER TABLE "Orders" RENAME COLUMN "LegacyUserId" TO "UserId";
            ALTER TABLE "OrderItems" RENAME COLUMN "LegacyOrderId" TO "OrderId";
            ALTER TABLE "OrderItems" RENAME COLUMN "LegacyProductId" TO "ProductId";
            ALTER TABLE "StockReservations" RENAME COLUMN "LegacyOrderId" TO "OrderId";
            ALTER TABLE "StockReservations" RENAME COLUMN "LegacyProductId" TO "ProductId";

            ALTER TABLE "Categories" ALTER COLUMN "Id" ADD GENERATED BY DEFAULT AS IDENTITY;
            ALTER TABLE "Users" ALTER COLUMN "Id" ADD GENERATED BY DEFAULT AS IDENTITY;
            ALTER TABLE "Products" ALTER COLUMN "Id" ADD GENERATED BY DEFAULT AS IDENTITY;
            ALTER TABLE "Orders" ALTER COLUMN "Id" ADD GENERATED BY DEFAULT AS IDENTITY;
            ALTER TABLE "OrderItems" ALTER COLUMN "Id" ADD GENERATED BY DEFAULT AS IDENTITY;
            ALTER TABLE "StockReservations" ALTER COLUMN "Id" ADD GENERATED BY DEFAULT AS IDENTITY;

            SELECT setval(pg_get_serial_sequence('"Categories"', 'Id'), COALESCE(MAX("Id"), 1), COUNT(*) > 0) FROM "Categories";
            SELECT setval(pg_get_serial_sequence('"Users"', 'Id'), COALESCE(MAX("Id"), 1), COUNT(*) > 0) FROM "Users";
            SELECT setval(pg_get_serial_sequence('"Products"', 'Id'), COALESCE(MAX("Id"), 1), COUNT(*) > 0) FROM "Products";
            SELECT setval(pg_get_serial_sequence('"Orders"', 'Id'), COALESCE(MAX("Id"), 1), COUNT(*) > 0) FROM "Orders";
            SELECT setval(pg_get_serial_sequence('"OrderItems"', 'Id'), COALESCE(MAX("Id"), 1), COUNT(*) > 0) FROM "OrderItems";
            SELECT setval(pg_get_serial_sequence('"StockReservations"', 'Id'), COALESCE(MAX("Id"), 1), COUNT(*) > 0) FROM "StockReservations";

            ALTER TABLE "Categories" ADD CONSTRAINT "PK_Categories" PRIMARY KEY ("Id");
            ALTER TABLE "Users" ADD CONSTRAINT "PK_Users" PRIMARY KEY ("Id");
            ALTER TABLE "Products" ADD CONSTRAINT "PK_Products" PRIMARY KEY ("Id");
            ALTER TABLE "Orders" ADD CONSTRAINT "PK_Orders" PRIMARY KEY ("Id");
            ALTER TABLE "OrderItems" ADD CONSTRAINT "PK_OrderItems" PRIMARY KEY ("Id");
            ALTER TABLE "StockReservations" ADD CONSTRAINT "PK_StockReservations" PRIMARY KEY ("Id");

            ALTER TABLE "Products" ADD CONSTRAINT "FK_Products_Categories_CategoryId"
                FOREIGN KEY ("CategoryId") REFERENCES "Categories" ("Id") ON DELETE RESTRICT;
            ALTER TABLE "Orders" ADD CONSTRAINT "FK_Orders_Users_UserId"
                FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE;
            ALTER TABLE "OrderItems" ADD CONSTRAINT "FK_OrderItems_Orders_OrderId"
                FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE CASCADE;
            ALTER TABLE "OrderItems" ADD CONSTRAINT "FK_OrderItems_Products_ProductId"
                FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE RESTRICT;
            ALTER TABLE "StockReservations" ADD CONSTRAINT "FK_StockReservations_Orders_OrderId"
                FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE CASCADE;
            ALTER TABLE "StockReservations" ADD CONSTRAINT "FK_StockReservations_Products_ProductId"
                FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE RESTRICT;

            CREATE INDEX "IX_Products_CategoryId" ON "Products" ("CategoryId");
            CREATE INDEX "IX_Orders_UserId" ON "Orders" ("UserId");
            CREATE INDEX "IX_OrderItems_OrderId" ON "OrderItems" ("OrderId");
            CREATE INDEX "IX_OrderItems_ProductId" ON "OrderItems" ("ProductId");
            CREATE INDEX "IX_StockReservations_OrderId" ON "StockReservations" ("OrderId");
            CREATE INDEX "IX_StockReservations_ProductId" ON "StockReservations" ("ProductId");

            ALTER TABLE "ProcessedWebhookEvents"
                ALTER COLUMN "Id" TYPE integer USING "Id"::integer;
            """);
    }
}
