using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusMarketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class ademprq : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "InstallationRequests",
                newName: "EmployeeStatus");

            migrationBuilder.RenameColumn(
                name: "RejectionReason",
                table: "InstallationRequests",
                newName: "EmployeeRejectionReason");

            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                table: "InstallationRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdminRejectionReason",
                table: "InstallationRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdminStatus",
                table: "InstallationRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "AssignedEmployeeId",
                table: "InstallationRequests",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 12, 14, 23, 572, DateTimeKind.Local).AddTicks(561));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 12, 14, 23, 572, DateTimeKind.Local).AddTicks(581));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 12, 14, 23, 572, DateTimeKind.Local).AddTicks(584));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 12, 14, 23, 572, DateTimeKind.Local).AddTicks(587));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 12, 14, 23, 572, DateTimeKind.Local).AddTicks(590));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 12, 14, 23, 572, DateTimeKind.Local).AddTicks(592));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 12, 14, 23, 572, DateTimeKind.Local).AddTicks(595));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 12, 14, 23, 572, DateTimeKind.Local).AddTicks(597));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "InstallationRequests");

            migrationBuilder.DropColumn(
                name: "AdminRejectionReason",
                table: "InstallationRequests");

            migrationBuilder.DropColumn(
                name: "AdminStatus",
                table: "InstallationRequests");

            migrationBuilder.DropColumn(
                name: "AssignedEmployeeId",
                table: "InstallationRequests");

            migrationBuilder.RenameColumn(
                name: "EmployeeStatus",
                table: "InstallationRequests",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "EmployeeRejectionReason",
                table: "InstallationRequests",
                newName: "RejectionReason");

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
        }
    }
}
