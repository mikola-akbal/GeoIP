using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class UkrainianPostalCode_Address_Phone : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "UkrainianPostalCodes",
                type: "NVARCHAR(MAX)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "UkrainianPostalCodes",
                type: "NVARCHAR(MAX)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "UkrainianPostalCodes");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "UkrainianPostalCodes");
        }
    }
}
