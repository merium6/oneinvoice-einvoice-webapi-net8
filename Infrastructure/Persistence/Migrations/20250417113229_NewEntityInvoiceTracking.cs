using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NewEntityInvoiceTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.EnsureSchema(
            //    name: "Logs");

            //migrationBuilder.EnsureSchema(
            //    name: "Auth");

            //migrationBuilder.CreateTable(
            //    name: "InvoiceLogs",
            //    schema: "Logs",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        InvoiceId = table.Column<int>(type: "int", maxLength: 10, nullable: true),
            //        UuId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
            //        MethodName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
            //        CreatedDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        Message = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
            //        InnerException = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
            //        StackTrace = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
            //        ExceptionDetail = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
            //        LogLevel = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_InvoiceLogs", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_InvoiceLogs_Invoices_InvoiceId",
            //            column: x => x.InvoiceId,
            //            principalSchema: "Invoice",
            //            principalTable: "Invoices",
            //            principalColumn: "Id");
            //    });

            migrationBuilder.CreateTable(
                name: "InvoiceTrackings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceId = table.Column<int>(type: "int", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubmissionUid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uuid = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InvoiceLhdnStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceTrackings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceTrackings_Companies_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvoiceTrackings_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalSchema: "Invoice",
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            //migrationBuilder.CreateTable(
            //    name: "OneTimePassword",
            //    schema: "Auth",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            //        OtpCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            //        ExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        IsUsed = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_OneTimePassword", x => x.Id);
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "IX_InvoiceLogs_InvoiceId",
            //    schema: "Logs",
            //    table: "InvoiceLogs",
            //    column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceTrackings_InvoiceId",
                table: "InvoiceTrackings",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceTrackings_SupplierId",
                table: "InvoiceTrackings",
                column: "SupplierId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "InvoiceLogs",
            //    schema: "Logs");

            migrationBuilder.DropTable(
                name: "InvoiceTrackings");

            //migrationBuilder.DropTable(
            //    name: "OneTimePassword",
            //    schema: "Auth");
        }
    }
}
