using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MaverickBank.Migrations
{
    /// <inheritdoc />
    public partial class SeedLoanTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "LoanTypeMasters",
                columns: new[] { "LoanTypeId", "InterestRate", "LoanTypeName", "MaxLoanAmount", "MaxTenureMonths" },
                values: new object[,]
                {
                    { 1, 8.5m, "Home Loan", 0m, 240 },
                    { 2, 6.9m, "Education Loan", 0m, 120 },
                    { 3, 11.5m, "Personal Loan", 0m, 60 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "LoanTypeMasters",
                keyColumn: "LoanTypeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LoanTypeMasters",
                keyColumn: "LoanTypeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LoanTypeMasters",
                keyColumn: "LoanTypeId",
                keyValue: 3);
        }
    }
}
