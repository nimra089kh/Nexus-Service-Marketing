using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NexusMarketingSystem.Migrations
{
    /// <inheritdoc />
    public partial class _2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "InternetPlans",
                keyColumn: "Id",
                keyValue: 18);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "InternetPlans",
                columns: new[] { "Id", "Category", "LocalCallCharges", "PlanName", "PlanType", "Price", "Rental", "SmsToMobiles", "StdCalls", "Validity" },
                values: new object[,]
                {
                    { 1, "Dialup", null, "10 Hrs", "Hourly Basis", 50m, null, null, null, "1 Month" },
                    { 2, "Dialup", null, "30 Hrs", "Hourly Basis", 130m, null, null, null, "3 Months" },
                    { 3, "Dialup", null, "60 Hrs", "Hourly Basis", 260m, null, null, null, "6 Months" },
                    { 4, "Dialup", null, "Monthly", "Unlimited 28Kbps", 75m, null, null, null, "1 Month" },
                    { 5, "Dialup", null, "Quarterly", "Unlimited 28Kbps", 150m, null, null, null, "3 Months" },
                    { 6, "Dialup", null, "Monthly", "Unlimited 56Kbps", 100m, null, null, null, "1 Month" },
                    { 7, "Dialup", null, "Quarterly", "Unlimited 56Kbps", 180m, null, null, null, "3 Months" },
                    { 8, "Broadband", null, "30 Hrs", "Hourly Basis", 175m, null, null, null, "1 Month" },
                    { 9, "Broadband", null, "60 Hrs", "Hourly Basis", 315m, null, null, null, "6 Months" },
                    { 10, "Broadband", null, "Monthly", "Unlimited 64Kbps", 225m, null, null, null, "1 Month" },
                    { 11, "Broadband", null, "Quarterly", "Unlimited 64Kbps", 400m, null, null, null, "3 Months" },
                    { 12, "Broadband", null, "Monthly", "Unlimited 128Kbps", 350m, null, null, null, "1 Month" },
                    { 13, "Broadband", null, "Quarterly", "Unlimited 128Kbps", 445m, null, null, null, "3 Months" },
                    { 14, "Landline", 0.55m, "Unlimited", "Local Plans", 0m, 75m, null, null, "1 Year" },
                    { 15, "Landline", 0.55m, "Monthly", "Local Plans", 0m, 35m, null, null, "1 Month" },
                    { 16, "Landline", 0.55m, "Monthly", "STD Plans", 0m, 125m, 1m, 2.25m, "1 Month" },
                    { 17, "Landline", 0.55m, "Half Yearly", "STD Plans", 0m, 420m, 1.15m, 2m, "6 Months" },
                    { 18, "Landline", 0.55m, "Yearly", "STD Plans", 0m, 750m, 1.25m, 1.75m, "1 Year" }
                });
        }
    }
}
