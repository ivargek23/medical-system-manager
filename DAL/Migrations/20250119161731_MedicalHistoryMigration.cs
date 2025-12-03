using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class MedicalHistoryMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_illness_medical_history_medical_history_id",
                table: "illness");

            migrationBuilder.RenameColumn(
                name: "medical_history_id",
                table: "illness",
                newName: "MedicalHistoryId");

            migrationBuilder.RenameIndex(
                name: "IX_illness_medical_history_id",
                table: "illness",
                newName: "IX_illness_MedicalHistoryId");

            migrationBuilder.AddColumn<DateTime>(
                name: "end_date",
                table: "medical_history",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "medical_history",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "start_date",
                table: "medical_history",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_illness_medical_history_MedicalHistoryId",
                table: "illness",
                column: "MedicalHistoryId",
                principalTable: "medical_history",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_illness_medical_history_MedicalHistoryId",
                table: "illness");

            migrationBuilder.DropColumn(
                name: "end_date",
                table: "medical_history");

            migrationBuilder.DropColumn(
                name: "name",
                table: "medical_history");

            migrationBuilder.DropColumn(
                name: "start_date",
                table: "medical_history");

            migrationBuilder.RenameColumn(
                name: "MedicalHistoryId",
                table: "illness",
                newName: "medical_history_id");

            migrationBuilder.RenameIndex(
                name: "IX_illness_MedicalHistoryId",
                table: "illness",
                newName: "IX_illness_medical_history_id");

            migrationBuilder.AddForeignKey(
                name: "FK_illness_medical_history_medical_history_id",
                table: "illness",
                column: "medical_history_id",
                principalTable: "medical_history",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
