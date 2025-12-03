using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class IllnessTableMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "disease_end_date",
                table: "medical_history");

            migrationBuilder.DropColumn(
                name: "disease_name",
                table: "medical_history");

            migrationBuilder.DropColumn(
                name: "disease_start_date",
                table: "medical_history");

            migrationBuilder.AlterColumn<string>(
                name: "frequency",
                table: "prescription",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "duration",
                table: "prescription",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "illness",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    start_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    end_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    medical_history_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_illness", x => x.id);
                    table.ForeignKey(
                        name: "FK_illness_medical_history_medical_history_id",
                        column: x => x.medical_history_id,
                        principalTable: "medical_history",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_illness_medical_history_id",
                table: "illness",
                column: "medical_history_id");

            migrationBuilder.AddForeignKey(
                name: "FK_prescription_doctor_doctor_id",
                table: "prescription",
                column: "doctor_id",
                principalTable: "doctor",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_prescription_doctor_doctor_id",
                table: "prescription");

            migrationBuilder.DropTable(
                name: "illness");

            migrationBuilder.AlterColumn<string>(
                name: "frequency",
                table: "prescription",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "duration",
                table: "prescription",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<DateTime>(
                name: "disease_end_date",
                table: "medical_history",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "disease_name",
                table: "medical_history",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "disease_start_date",
                table: "medical_history",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_prescription_doctor_doctor_id",
                table: "prescription",
                column: "doctor_id",
                principalTable: "doctor",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
