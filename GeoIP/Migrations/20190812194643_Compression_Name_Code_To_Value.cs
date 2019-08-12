using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class Compression_Name_Code_To_Value : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "TimeZones",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "RegionNames",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "RegionCodes",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "PostalCodes",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ISPs",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "CountryNames",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "CountryCodes",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ContinentNames",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "ContinentCodes",
                newName: "Value");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Cities",
                newName: "Value");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Value",
                table: "TimeZones",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "RegionNames",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "RegionCodes",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "PostalCodes",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "ISPs",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "CountryNames",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "CountryCodes",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "ContinentNames",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "ContinentCodes",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "Value",
                table: "Cities",
                newName: "Name");
        }
    }
}
