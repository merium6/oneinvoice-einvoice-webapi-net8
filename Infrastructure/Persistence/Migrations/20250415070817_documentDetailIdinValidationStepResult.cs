using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class documentDetailIdinValidationStepResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DocumentDetailId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ValidationStepResults_DocumentDetailId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults",
                column: "DocumentDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_ValidationStepResults_DocumentDetails_DocumentDetailId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults",
                column: "DocumentDetailId",
                principalSchema: "InvoiceResponse",
                principalTable: "DocumentDetails",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ValidationStepResults_DocumentDetails_DocumentDetailId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults");

            migrationBuilder.DropIndex(
                name: "IX_ValidationStepResults_DocumentDetailId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults");

            migrationBuilder.DropColumn(
                name: "DocumentDetailId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults");
        }
    }
}
