using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentExit.Migrations
{
    /// <inheritdoc />
    public partial class SeedStudents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Name", "QRCode" },
                values: new object[,]
                {
                    { 1, "Aysla Roypen", "AYSLA001" },
                    { 2, "Craig Wentzel", "CRAIG001" },
                    { 3, "Elijah Davids", "ELIJAH001" },
                    { 4, "Lee Anne Williams", "LEE001" },
                    { 5, "Luna Williams", "LUNA001" },
                    { 6, "Nahum Davids", "NAHUM001" },
                    { 7, "Robyn Davids", "ROBYN001" },
                    { 8, "Zachary Roypen", "ZACH001" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Scans_StudentId",
                table: "Scans",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Authorizations_StudentId",
                table: "Authorizations",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_StudentId",
                table: "Alerts",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Alerts_Students_StudentId",
                table: "Alerts",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Authorizations_Students_StudentId",
                table: "Authorizations",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Scans_Students_StudentId",
                table: "Scans",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alerts_Students_StudentId",
                table: "Alerts");

            migrationBuilder.DropForeignKey(
                name: "FK_Authorizations_Students_StudentId",
                table: "Authorizations");

            migrationBuilder.DropForeignKey(
                name: "FK_Scans_Students_StudentId",
                table: "Scans");

            migrationBuilder.DropIndex(
                name: "IX_Scans_StudentId",
                table: "Scans");

            migrationBuilder.DropIndex(
                name: "IX_Authorizations_StudentId",
                table: "Authorizations");

            migrationBuilder.DropIndex(
                name: "IX_Alerts_StudentId",
                table: "Alerts");

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
