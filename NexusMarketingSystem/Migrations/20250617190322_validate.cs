using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusMarketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class validate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 18, 0, 3, 20, 438, DateTimeKind.Local).AddTicks(4853));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 18, 0, 3, 20, 438, DateTimeKind.Local).AddTicks(4873));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 18, 0, 3, 20, 438, DateTimeKind.Local).AddTicks(4877));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 18, 0, 3, 20, 438, DateTimeKind.Local).AddTicks(4881));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 18, 0, 3, 20, 438, DateTimeKind.Local).AddTicks(4885));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 18, 0, 3, 20, 438, DateTimeKind.Local).AddTicks(4888));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 18, 0, 3, 20, 438, DateTimeKind.Local).AddTicks(4892));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 18, 0, 3, 20, 438, DateTimeKind.Local).AddTicks(4895));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
