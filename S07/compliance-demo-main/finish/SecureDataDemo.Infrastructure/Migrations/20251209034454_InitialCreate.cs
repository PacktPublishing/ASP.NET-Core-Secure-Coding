using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SecureDataDemo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Actor = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Action = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    EntityName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    EntityId = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Details = table.Column<string>(type: "TEXT", nullable: false),
                    Hash = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                    PreviousHash = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    NationalId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    AddressLine1 = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastUpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsAnonymized = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedOn = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderNumber = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ArchivedOn = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaymentDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    CardHolderName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    CardNumberLast4 = table.Column<string>(type: "TEXT", maxLength: 4, nullable: false),
                    CardToken = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    BillingEmail = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AuditLogs",
                columns: new[] { "Id", "Action", "Actor", "Details", "EntityId", "EntityName", "Hash", "PreviousHash", "Timestamp" },
                values: new object[,]
                {
                    { 1, "CreateCustomer", "System", "{\"FullName\":\"John Doe\",\"Email\":\"john.doe@example.com\"}", "1", "Customer", null, null, new DateTime(2024, 1, 15, 10, 1, 0, 0, DateTimeKind.Utc) },
                    { 2, "CreateOrder", "System", "{\"OrderNumber\":\"ORD-2024-001\",\"TotalAmount\":149.99}", "1", "Order", null, null, new DateTime(2024, 1, 16, 11, 1, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "AddressLine1", "City", "Country", "CreatedOn", "DeletedOn", "Email", "FullName", "IsAnonymized", "LastUpdatedOn", "NationalId", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "123 Main Street", "New York", "USA", new DateTime(2024, 1, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "john.doe@example.com", "John Doe", false, new DateTime(2024, 1, 15, 10, 0, 0, 0, DateTimeKind.Utc), "123-45-6789", "+1-555-0101" },
                    { 2, "456 Oak Avenue", "Los Angeles", "USA", new DateTime(2024, 2, 20, 14, 30, 0, 0, DateTimeKind.Utc), null, "jane.smith@example.com", "Jane Smith", false, new DateTime(2024, 2, 20, 14, 30, 0, 0, DateTimeKind.Utc), "987-65-4321", "+1-555-0102" },
                    { 3, "789 High Street", "London", "UK", new DateTime(2024, 3, 10, 9, 15, 0, 0, DateTimeKind.Utc), null, "bob.johnson@example.com", "Bob Johnson", false, new DateTime(2024, 3, 10, 9, 15, 0, 0, DateTimeKind.Utc), "AB123456C", "+44-20-7123-4567" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "ArchivedOn", "CreatedOn", "CustomerId", "Notes", "OrderNumber", "TotalAmount" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2024, 1, 16, 11, 0, 0, 0, DateTimeKind.Utc), 1, "Express shipping requested", "ORD-2024-001", 149.99m },
                    { 2, null, new DateTime(2024, 2, 5, 15, 20, 0, 0, DateTimeKind.Utc), 1, null, "ORD-2024-002", 89.50m },
                    { 3, null, new DateTime(2024, 2, 21, 10, 45, 0, 0, DateTimeKind.Utc), 2, "Gift wrap - Birthday card included", "ORD-2024-003", 299.99m },
                    { 4, null, new DateTime(2024, 3, 12, 13, 30, 0, 0, DateTimeKind.Utc), 3, "Customer called about delivery address", "ORD-2024-004", 199.00m }
                });

            migrationBuilder.InsertData(
                table: "PaymentDetails",
                columns: new[] { "Id", "BillingEmail", "CardHolderName", "CardNumberLast4", "CardToken", "OrderId" },
                values: new object[,]
                {
                    { 1, "john.doe@example.com", "John Doe", "4242", "tok_visa_4242424242424242", 1 },
                    { 2, "john.doe@example.com", "John Doe", "4242", "tok_visa_4242424242424242", 2 },
                    { 3, "jane.smith@example.com", "Jane Smith", "1234", "tok_mastercard_5555555555554444", 3 },
                    { 4, "bob.johnson@example.com", "Bob Johnson", "8888", "tok_amex_378282246310005", 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Timestamp",
                table: "AuditLogs",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentDetails_OrderId",
                table: "PaymentDetails",
                column: "OrderId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "PaymentDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
