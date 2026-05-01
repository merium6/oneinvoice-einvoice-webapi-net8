using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateInviceLogAddUuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLogs_Invoices_InvoiceId",
                schema: "Logs",
                table: "InvoiceLogs");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                schema: "Logs",
                table: "InvoiceLogs",
                newName: "UuId");

            migrationBuilder.AlterColumn<int>(
                name: "InvoiceId",
                schema: "Logs",
                table: "InvoiceLogs",
                type: "int",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 10);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLogs_Invoices_InvoiceId",
                schema: "Logs",
                table: "InvoiceLogs",
                column: "InvoiceId",
                principalSchema: "Invoice",
                principalTable: "Invoices",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLogs_Invoices_InvoiceId",
                schema: "Logs",
                table: "InvoiceLogs");

            migrationBuilder.RenameColumn(
                name: "UuId",
                schema: "Logs",
                table: "InvoiceLogs",
                newName: "ClientId");

            migrationBuilder.AlterColumn<int>(
                name: "InvoiceId",
                schema: "Logs",
                table: "InvoiceLogs",
                type: "int",
                maxLength: 10,
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLogs_Invoices_InvoiceId",
                schema: "Logs",
                table: "InvoiceLogs",
                column: "InvoiceId",
                principalSchema: "Invoice",
                principalTable: "Invoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
