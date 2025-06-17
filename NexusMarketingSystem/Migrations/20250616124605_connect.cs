using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusMarketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class connect : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InternetPlanId",
                table: "Customers",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 17, 46, 3, 556, DateTimeKind.Local).AddTicks(3472));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 17, 46, 3, 556, DateTimeKind.Local).AddTicks(3494));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 17, 46, 3, 556, DateTimeKind.Local).AddTicks(3497));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 17, 46, 3, 556, DateTimeKind.Local).AddTicks(3500));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 17, 46, 3, 556, DateTimeKind.Local).AddTicks(3503));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 17, 46, 3, 556, DateTimeKind.Local).AddTicks(3507));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 17, 46, 3, 556, DateTimeKind.Local).AddTicks(3509));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 17, 46, 3, 556, DateTimeKind.Local).AddTicks(3512));

            migrationBuilder.CreateIndex(
                name: "IX_Customers_InternetPlanId",
                table: "Customers",
                column: "InternetPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_InternetPlans_InternetPlanId",
                table: "Customers",
                column: "InternetPlanId",
                principalTable: "InternetPlans",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_InternetPlans_InternetPlanId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_InternetPlanId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "InternetPlanId",
                table: "Customers");

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 14, 43, 10, 361, DateTimeKind.Local).AddTicks(6999));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 14, 43, 10, 361, DateTimeKind.Local).AddTicks(7030));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 14, 43, 10, 361, DateTimeKind.Local).AddTicks(7040));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 14, 43, 10, 361, DateTimeKind.Local).AddTicks(7050));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 14, 43, 10, 361, DateTimeKind.Local).AddTicks(7060));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 14, 43, 10, 361, DateTimeKind.Local).AddTicks(7070));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 14, 43, 10, 361, DateTimeKind.Local).AddTicks(7079));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 16, 14, 43, 10, 361, DateTimeKind.Local).AddTicks(7089));
        }
    }
}
