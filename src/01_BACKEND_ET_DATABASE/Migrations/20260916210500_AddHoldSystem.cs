using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EngagementCitoyen.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddHoldSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Inscriptions_ActiviteId_CitoyenId",
                table: "Inscriptions");

            migrationBuilder.AlterColumn<int>(
                name: "CitoyenId",
                table: "Inscriptions",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateExpiration",
                table: "Inscriptions",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ReservationToken",
                table: "Inscriptions",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_ActiviteId_CitoyenId",
                table: "Inscriptions",
                columns: new[] { "ActiviteId", "CitoyenId" });

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_ReservationToken",
                table: "Inscriptions",
                column: "ReservationToken",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Inscriptions_ActiviteId_CitoyenId",
                table: "Inscriptions");

            migrationBuilder.DropIndex(
                name: "IX_Inscriptions_ReservationToken",
                table: "Inscriptions");

            migrationBuilder.DropColumn(
                name: "DateExpiration",
                table: "Inscriptions");

            migrationBuilder.DropColumn(
                name: "ReservationToken",
                table: "Inscriptions");

            migrationBuilder.AlterColumn<int>(
                name: "CitoyenId",
                table: "Inscriptions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_ActiviteId_CitoyenId",
                table: "Inscriptions",
                columns: new[] { "ActiviteId", "CitoyenId" },
                unique: true);
        }
    }
}
