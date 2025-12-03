using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class TypeOfMedicationEnumMigration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "type_of_medication",
                table: "medication");

            // Recreate the column with the correct type
            migrationBuilder.AddColumn<int>(
                name: "type_of_medication",
                table: "medication",
                type: "integer",
                nullable: false,
                defaultValue: 0); // Default value can be adjusted as needed
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "type_of_medication",
                table: "medication");

            // Recreate the column with the old type
            migrationBuilder.AddColumn<string>(
                name: "type_of_medication",
                table: "medication",
                type: "text",
                nullable: false);
        }
    }
}
