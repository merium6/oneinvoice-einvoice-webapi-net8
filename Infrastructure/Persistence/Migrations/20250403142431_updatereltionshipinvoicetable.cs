using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class updatereltionshipinvoicetable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_EInvoiceTypes_EInvoiceTypeId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceTypeCodeId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "ShippingRecipientAddressId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_EInvoiceTypes_EInvoiceTypeId",
                schema: "Invoice",
                table: "Invoices",
                column: "EInvoiceTypeId",
                principalSchema: "GeneralSettings",
                principalTable: "EInvoiceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_EInvoiceTypes_EInvoiceTypeId",
                schema: "Invoice",
                table: "Invoices");

            migrationBuilder.AddColumn<int>(
                name: "InvoiceTypeCodeId",
                schema: "Invoice",
                table: "Invoices",
                type: "int",
                maxLength: 10,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShippingRecipientAddressId",
                schema: "Invoice",
                table: "Invoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_EInvoiceTypes_EInvoiceTypeId",
                schema: "Invoice",
                table: "Invoices",
                column: "EInvoiceTypeId",
                principalSchema: "GeneralSettings",
                principalTable: "EInvoiceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
