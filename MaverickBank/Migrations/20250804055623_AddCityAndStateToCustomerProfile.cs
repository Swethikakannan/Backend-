using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaverickBank.Migrations
{
    /// <inheritdoc />
    public partial class AddCityAndStateToCustomerProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "CustomerProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "State",
                table: "CustomerProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                table: "CustomerProfiles");

            migrationBuilder.DropColumn(
                name: "State",
                table: "CustomerProfiles");
        }
    }
}
