using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MaverickBank.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTransactionAndSeedAccountType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TransactionTypeMasters",
                columns: new[] { "TransactionTypeId", "TransactionTypeName" },
                values: new object[,]
                {
                    { 1, "Deposit" },
                    { 2, "Withdrawal" },
                    { 3, "Transfer" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TransactionTypeMasters",
                keyColumn: "TransactionTypeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TransactionTypeMasters",
                keyColumn: "TransactionTypeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TransactionTypeMasters",
                keyColumn: "TransactionTypeId",
                keyValue: 3);
        }
    }
}
