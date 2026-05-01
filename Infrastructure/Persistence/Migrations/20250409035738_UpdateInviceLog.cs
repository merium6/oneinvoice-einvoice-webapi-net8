using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateInviceLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Exception",
                schema: "Logs",
                table: "InvoiceLogs");

            migrationBuilder.AddColumn<string>(
                name: "InnerException",
                schema: "Logs",
                table: "InvoiceLogs",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StackTrace",
                schema: "Logs",
                table: "InvoiceLogs",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InnerException",
                schema: "Logs",
                table: "InvoiceLogs");

            migrationBuilder.DropColumn(
                name: "StackTrace",
                schema: "Logs",
                table: "InvoiceLogs");

            migrationBuilder.AddColumn<string>(
                name: "Exception",
                schema: "Logs",
                table: "InvoiceLogs",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
