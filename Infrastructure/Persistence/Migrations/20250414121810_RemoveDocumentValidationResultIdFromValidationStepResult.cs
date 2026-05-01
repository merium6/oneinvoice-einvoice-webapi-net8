using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDocumentValidationResultIdFromValidationStepResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ValidationStepResults_DocumentValidationResults_DocumentValidationResultId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults");

            migrationBuilder.AlterColumn<int>(
                name: "DocumentValidationResultId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "InvoiceResponseErrorInvoiceResponseError",
                schema: "InvoiceResponse",
                columns: table => new
                {
                    ChildrenId = table.Column<int>(type: "int", nullable: false),
                    InnerErrorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceResponseErrorInvoiceResponseError", x => new { x.ChildrenId, x.InnerErrorId });
                    table.ForeignKey(
                        name: "FK_InvoiceResponseErrorInvoiceResponseError_InvoiceResponseErrors_ChildrenId",
                        column: x => x.ChildrenId,
                        principalSchema: "InvoiceResponse",
                        principalTable: "InvoiceResponseErrors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InvoiceResponseErrorInvoiceResponseError_InvoiceResponseErrors_InnerErrorId",
                        column: x => x.InnerErrorId,
                        principalSchema: "InvoiceResponse",
                        principalTable: "InvoiceResponseErrors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceResponseErrorInvoiceResponseError_InnerErrorId",
                schema: "InvoiceResponse",
                table: "InvoiceResponseErrorInvoiceResponseError",
                column: "InnerErrorId");

            migrationBuilder.AddForeignKey(
                name: "FK_ValidationStepResults_DocumentValidationResults_DocumentValidationResultId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults",
                column: "DocumentValidationResultId",
                principalSchema: "InvoiceResponse",
                principalTable: "DocumentValidationResults",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ValidationStepResults_DocumentValidationResults_DocumentValidationResultId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults");

            migrationBuilder.DropTable(
                name: "InvoiceResponseErrorInvoiceResponseError",
                schema: "InvoiceResponse");

            migrationBuilder.AlterColumn<int>(
                name: "DocumentValidationResultId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ValidationStepResults_DocumentValidationResults_DocumentValidationResultId",
                schema: "InvoiceResponse",
                table: "ValidationStepResults",
                column: "DocumentValidationResultId",
                principalSchema: "InvoiceResponse",
                principalTable: "DocumentValidationResults",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
