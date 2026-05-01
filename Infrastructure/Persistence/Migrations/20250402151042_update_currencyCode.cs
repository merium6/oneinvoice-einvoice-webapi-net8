using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class update_currencyCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLineItems_CurrencyCodes_CurrencyCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems");

            migrationBuilder.DropIndex(
                name: "IX_InvoiceLineItems_CurrencyCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems");

            migrationBuilder.DropColumn(
                name: "CurrencyCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems");

            migrationBuilder.AddColumn<int>(
                name: "CurrencyCodeId",
                schema: "Invoice",
                table: "Invoices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_CurrencyCodeId",
                schema: "Invoice",
                table: "Invoices",
                column: "CurrencyCodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_CurrencyCodes_CurrencyCodeId",
                schema: "Invoice",
                table: "Invoices",
                column: "CurrencyCodeId",
                principalSchema: "GeneralSettings",
                principalTable: "CurrencyCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_CurrencyCodes_CurrencyCodeId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_CurrencyCodeId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "CurrencyCodeId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.AddColumn<int>(
                name: "CurrencyCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceLineItems_CurrencyCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                column: "CurrencyCodeId");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLineItems_CurrencyCodes_CurrencyCodeId",
                schema: "Invoice",
                table: "InvoiceLineItems",
                column: "CurrencyCodeId",
                principalSchema: "GeneralSettings",
                principalTable: "CurrencyCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
