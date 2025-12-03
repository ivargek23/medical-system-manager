using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "check_up_type",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_check_up_type", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "medication",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    type_of_medication = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medication", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "patient",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    first_name = table.Column<string>(type: "text", nullable: false),
                    last_name = table.Column<string>(type: "text", nullable: false),
                    oib = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    date_of_birth = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    sex = table.Column<char>(type: "character(1)", maxLength: 1, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "check_up",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    patient_id = table.Column<long>(type: "bigint", nullable: false),
                    check_up_type_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_check_up", x => x.id);
                    table.ForeignKey(
                        name: "FK_check_up_check_up_type_check_up_type_id",
                        column: x => x.check_up_type_id,
                        principalTable: "check_up_type",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_check_up_patient_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patient",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "medical_history",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    disease_name = table.Column<string>(type: "text", nullable: false),
                    disease_start_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    disease_end_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    patient_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medical_history", x => x.id);
                    table.ForeignKey(
                        name: "FK_medical_history_patient_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patient",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "prescription",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    frequency = table.Column<string>(type: "text", nullable: false),
                    duration = table.Column<string>(type: "text", nullable: false),
                    patient_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prescription", x => x.id);
                    table.ForeignKey(
                        name: "FK_prescription_patient_patient_id",
                        column: x => x.patient_id,
                        principalTable: "patient",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "examination_file",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    file_path = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    file_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    check_up_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_examination_file", x => x.id);
                    table.ForeignKey(
                        name: "FK_examination_file_check_up_check_up_id",
                        column: x => x.check_up_id,
                        principalTable: "check_up",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.InsertData(
                table: "check_up_type",
                columns: new[] { "id", "code", "name" },
                values: new object[,]
                {
                    { 1L, "GP", "Opći tjelesni pregled" },
                    { 2L, "KRV", "Test krvi" },
                    { 3L, "X-RAY", "Rendgensko skeniranje" },
                    { 4L, "CT", "CT sken" },
                    { 5L, "MR", "MRI sken" },
                    { 6L, "ULTRA", "Ultrazvuk" },
                    { 7L, "EKG", "Elektrokardiogram" },
                    { 8L, "ECHO", "Ehokardiogram" },
                    { 9L, "EYE", "Pregled očiju" },
                    { 10L, "DERM", "Dermatološki pregled" },
                    { 11L, "DENTA", "Pregled zuba" },
                    { 12L, "MAMMO", "Mamografija" },
                    { 13L, "NEURO", "Neurološki pregled" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_check_up_check_up_type_id",
                table: "check_up",
                column: "check_up_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_check_up_patient_id",
                table: "check_up",
                column: "patient_id");

            migrationBuilder.CreateIndex(
                name: "IX_examination_file_check_up_id",
                table: "examination_file",
                column: "check_up_id");

            migrationBuilder.CreateIndex(
                name: "IX_medical_history_patient_id",
                table: "medical_history",
                column: "patient_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_patient_oib",
                table: "patient",
                column: "oib",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_prescription_patient_id",
                table: "prescription",
                column: "patient_id");

            migrationBuilder.CreateIndex(
                name: "IX_prescription_medication_medication_id",
                table: "prescription_medication",
                column: "medication_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "examination_file");

            migrationBuilder.DropTable(
                name: "medical_history");

            migrationBuilder.DropTable(
                name: "prescription_medication");

            migrationBuilder.DropTable(
                name: "check_up");

            migrationBuilder.DropTable(
                name: "medication");

            migrationBuilder.DropTable(
                name: "prescription");

            migrationBuilder.DropTable(
                name: "check_up_type");

            migrationBuilder.DropTable(
                name: "patient");
        }
    }
}
