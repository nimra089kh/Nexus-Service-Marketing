using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusMarketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class installations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallationRequests_InternetPlans_InternetPlanId",
                table: "InstallationRequests");

            migrationBuilder.DropIndex(
                name: "IX_InstallationRequests_InternetPlanId",
                table: "InstallationRequests");

            migrationBuilder.DropColumn(
                name: "InternetPlanId",
                table: "InstallationRequests");

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 10, 55, 19, 352, DateTimeKind.Local).AddTicks(654));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 10, 55, 19, 352, DateTimeKind.Local).AddTicks(674));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 10, 55, 19, 352, DateTimeKind.Local).AddTicks(680));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 10, 55, 19, 352, DateTimeKind.Local).AddTicks(684));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 10, 55, 19, 352, DateTimeKind.Local).AddTicks(688));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 10, 55, 19, 352, DateTimeKind.Local).AddTicks(692));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 10, 55, 19, 352, DateTimeKind.Local).AddTicks(696));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 10, 55, 19, 352, DateTimeKind.Local).AddTicks(700));

            migrationBuilder.CreateIndex(
                name: "IX_InstallationRequests_SelectedPlanId",
                table: "InstallationRequests",
                column: "SelectedPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_InstallationRequests_InternetPlans_SelectedPlanId",
                table: "InstallationRequests",
                column: "SelectedPlanId",
                principalTable: "InternetPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstallationRequests_InternetPlans_SelectedPlanId",
                table: "InstallationRequests");

            migrationBuilder.DropIndex(
                name: "IX_InstallationRequests_SelectedPlanId",
                table: "InstallationRequests");

            migrationBuilder.AddColumn<int>(
                name: "InternetPlanId",
                table: "InstallationRequests",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 52, 10, 694, DateTimeKind.Local).AddTicks(9306));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 52, 10, 694, DateTimeKind.Local).AddTicks(9323));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 52, 10, 694, DateTimeKind.Local).AddTicks(9326));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 52, 10, 694, DateTimeKind.Local).AddTicks(9329));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 52, 10, 694, DateTimeKind.Local).AddTicks(9331));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 52, 10, 694, DateTimeKind.Local).AddTicks(9334));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 52, 10, 694, DateTimeKind.Local).AddTicks(9336));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 0, 52, 10, 694, DateTimeKind.Local).AddTicks(9339));

            migrationBuilder.CreateIndex(
                name: "IX_InstallationRequests_InternetPlanId",
                table: "InstallationRequests",
                column: "InternetPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_InstallationRequests_InternetPlans_InternetPlanId",
                table: "InstallationRequests",
                column: "InternetPlanId",
                principalTable: "InternetPlans",
                principalColumn: "Id");
        }
    }
}
