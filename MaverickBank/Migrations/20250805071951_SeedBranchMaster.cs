using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MaverickBank.Migrations
{
    /// <inheritdoc />
    public partial class SeedBranchMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address",
                table: "BranchMasters",
                newName: "Location");

            migrationBuilder.InsertData(
                table: "AccountTypeMasters",
                columns: new[] { "AccountTypeId", "AccountTypeName" },
                values: new object[,]
                {
                    { 1, "Savings" },
                    { 2, "Current" },
                    { 3, "Salary" },
                    { 4, "Fixed Deposit" }
                });

            migrationBuilder.InsertData(
                table: "BranchMasters",
                columns: new[] { "BranchId", "BranchName", "IfscCode", "Location" },
                values: new object[,]
                {
                    { 1, "Main Branch", "MAIN000001", "Coimbatore" },
                    { 2, "West Branch", "WEST000002", "Chennai" },
                    { 3, "TimesSquare", "EAST000003", "NewYork" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AccountTypeMasters",
                keyColumn: "AccountTypeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AccountTypeMasters",
                keyColumn: "AccountTypeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AccountTypeMasters",
                keyColumn: "AccountTypeId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AccountTypeMasters",
                keyColumn: "AccountTypeId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "BranchMasters",
                keyColumn: "BranchId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BranchMasters",
                keyColumn: "BranchId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "BranchMasters",
                keyColumn: "BranchId",
                keyValue: 3);

            migrationBuilder.RenameColumn(
                name: "Location",
                table: "BranchMasters",
                newName: "Address");
        }
    }
}
