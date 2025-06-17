using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusMarketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class nul : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPopular",
                table: "InternetPlans",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 47, 33, 656, DateTimeKind.Local).AddTicks(8157));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 47, 33, 656, DateTimeKind.Local).AddTicks(8178));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 47, 33, 656, DateTimeKind.Local).AddTicks(8183));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 47, 33, 656, DateTimeKind.Local).AddTicks(8185));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 47, 33, 656, DateTimeKind.Local).AddTicks(8187));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 47, 33, 656, DateTimeKind.Local).AddTicks(8190));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 47, 33, 656, DateTimeKind.Local).AddTicks(8193));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 47, 33, 656, DateTimeKind.Local).AddTicks(8195));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPopular",
                table: "InternetPlans");

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 43, 20, 967, DateTimeKind.Local).AddTicks(2513));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 43, 20, 967, DateTimeKind.Local).AddTicks(2531));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 43, 20, 967, DateTimeKind.Local).AddTicks(2535));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 43, 20, 967, DateTimeKind.Local).AddTicks(2537));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 43, 20, 967, DateTimeKind.Local).AddTicks(2540));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 43, 20, 967, DateTimeKind.Local).AddTicks(2542));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 43, 20, 967, DateTimeKind.Local).AddTicks(2545));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 17, 23, 43, 20, 967, DateTimeKind.Local).AddTicks(2547));
        }
    }
}
