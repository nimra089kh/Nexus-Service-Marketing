using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexusMarketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class faq : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 8, 20, 12, 28, 585, DateTimeKind.Local).AddTicks(7884));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 8, 20, 12, 28, 585, DateTimeKind.Local).AddTicks(7906));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 8, 20, 12, 28, 585, DateTimeKind.Local).AddTicks(7914));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 8, 20, 12, 28, 585, DateTimeKind.Local).AddTicks(7917));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 8, 20, 12, 28, 585, DateTimeKind.Local).AddTicks(7920));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 8, 20, 12, 28, 585, DateTimeKind.Local).AddTicks(7923));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 8, 20, 12, 28, 585, DateTimeKind.Local).AddTicks(7926));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 8, 20, 12, 28, 585, DateTimeKind.Local).AddTicks(7929));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 1,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 6, 21, 30, 26, 924, DateTimeKind.Local).AddTicks(5848));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 2,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 6, 21, 30, 26, 924, DateTimeKind.Local).AddTicks(5868));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 3,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 6, 21, 30, 26, 924, DateTimeKind.Local).AddTicks(5872));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 4,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 6, 21, 30, 26, 924, DateTimeKind.Local).AddTicks(5876));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 5,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 6, 21, 30, 26, 924, DateTimeKind.Local).AddTicks(5880));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 6,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 6, 21, 30, 26, 924, DateTimeKind.Local).AddTicks(5883));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 7,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 6, 21, 30, 26, 924, DateTimeKind.Local).AddTicks(5887));

            migrationBuilder.UpdateData(
                table: "Feedbacks",
                keyColumn: "Id",
                keyValue: 8,
                column: "SubmittedAt",
                value: new DateTime(2025, 6, 6, 21, 30, 26, 924, DateTimeKind.Local).AddTicks(5891));
        }
    }
}
