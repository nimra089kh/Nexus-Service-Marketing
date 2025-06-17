using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusMarketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class bii : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallationRequests_InternetPlans_InternetPlanId",
                table: "InstallationRequests");

            migrationBuilder.AlterColumn<int>(
                name: "InternetPlanId",
                table: "InstallationRequests",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 35, 32, 899, DateTimeKind.Local).AddTicks(105));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 35, 32, 899, DateTimeKind.Local).AddTicks(120));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 35, 32, 899, DateTimeKind.Local).AddTicks(123));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 35, 32, 899, DateTimeKind.Local).AddTicks(125));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 35, 32, 899, DateTimeKind.Local).AddTicks(128));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 35, 32, 899, DateTimeKind.Local).AddTicks(130));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 35, 32, 899, DateTimeKind.Local).AddTicks(133));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 35, 32, 899, DateTimeKind.Local).AddTicks(135));

            migrationBuilder.AddForeignKey(
                name: "FK_InstallationRequests_InternetPlans_InternetPlanId",
                table: "InstallationRequests",
                column: "InternetPlanId",
                principalTable: "InternetPlans",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallationRequests_InternetPlans_InternetPlanId",
                table: "InstallationRequests");

            migrationBuilder.AlterColumn<int>(
                name: "InternetPlanId",
                table: "InstallationRequests",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 31, 5, 825, DateTimeKind.Local).AddTicks(4061));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 31, 5, 825, DateTimeKind.Local).AddTicks(4080));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 31, 5, 825, DateTimeKind.Local).AddTicks(4082));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 31, 5, 825, DateTimeKind.Local).AddTicks(4086));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 31, 5, 825, DateTimeKind.Local).AddTicks(4089));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 31, 5, 825, DateTimeKind.Local).AddTicks(4093));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 31, 5, 825, DateTimeKind.Local).AddTicks(4097));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 31, 5, 825, DateTimeKind.Local).AddTicks(4099));

            migrationBuilder.AddForeignKey(
                name: "FK_InstallationRequests_InternetPlans_InternetPlanId",
                table: "InstallationRequests",
                column: "InternetPlanId",
                principalTable: "InternetPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
