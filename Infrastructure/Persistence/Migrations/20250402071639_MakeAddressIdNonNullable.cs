using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MakeAddressIdNonNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
              name: "AddressId",
              table: "Companies",
              type: "int",
              nullable: false,
              oldClrType: typeof(int),
              oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rollback: Make AddressId nullable again
            migrationBuilder.AlterColumn<int>(
                name: "AddressId",
                table: "Companies",
                type: "int",
                nullable: true,
                oldClrType: typeof(int));
        }
    }
}
