using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class ModelsUpdateMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "prescription_medication");

            migrationBuilder.AddColumn<long>(
                name: "medication_id",
                table: "prescription",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "dosage",
                table: "medication",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_prescription_medication_id",
                table: "prescription",
                column: "medication_id");

            migrationBuilder.AddForeignKey(
                name: "FK_prescription_medication_medication_id",
                table: "prescription",
                column: "medication_id",
                principalTable: "medication",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_prescription_medication_medication_id",
                table: "prescription");

            migrationBuilder.DropIndex(
                name: "IX_prescription_medication_id",
                table: "prescription");

            migrationBuilder.DropColumn(
                name: "medication_id",
                table: "prescription");

            migrationBuilder.DropColumn(
                name: "dosage",
                table: "medication");

            migrationBuilder.CreateTable(
                name: "prescription_medication",
                columns: table => new
                {
                    prescription_id = table.Column<long>(type: "bigint", nullable: false),
                    medication_id = table.Column<long>(type: "bigint", nullable: false),
                    dosage = table.Column<string>(type: "text", nullable: false),
                    frequency = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prescription_medication", x => new { x.prescription_id, x.medication_id });
                    table.ForeignKey(
                        name: "FK_prescription_medication_medication_medication_id",
                        column: x => x.medication_id,
                        principalTable: "medication",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_prescription_medication_prescription_prescription_id",
                        column: x => x.prescription_id,
                        principalTable: "prescription",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_prescription_medication_medication_id",
                table: "prescription_medication",
                column: "medication_id");
        }
    }
}
