using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class Remove_Default_Indexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
			migrationBuilder.DropIndex(
				name: "IX_IPv4Informations_CityId",
				table: "IPv4Informations");

			migrationBuilder.DropIndex(
				name: "IX_IPv4Informations_ContinentCodeId",
				table: "IPv4Informations");

			migrationBuilder.DropIndex(
				name: "IX_IPv4Informations_ContinentNameId",
				table: "IPv4Informations");

			migrationBuilder.DropIndex(
				name: "IX_IPv4Informations_CountryCodeId",
				table: "IPv4Informations");

			migrationBuilder.DropIndex(
				name: "IX_IPv4Informations_CountryNameId",
				table: "IPv4Informations");

			migrationBuilder.DropIndex(
				name: "IX_IPv4Informations_ISPId",
				table: "IPv4Informations");

			migrationBuilder.DropIndex(
				name: "IX_IPv4Informations_PostalCodeId",
				table: "IPv4Informations");

			migrationBuilder.DropIndex(
				name: "IX_IPv4Informations_RegionCodeId",
				table: "IPv4Informations");

			migrationBuilder.DropIndex(
				name: "IX_IPv4Informations_RegionNameId",
				table: "IPv4Informations");

			migrationBuilder.DropIndex(
				name: "IX_IPv4Informations_TimeZoneId",
				table: "IPv4Informations");

		}

		protected override void Down(MigrationBuilder migrationBuilder)
        {
			migrationBuilder.CreateIndex(
				name: "IX_IPv4Informations_CityId",
				table: "IPv4Informations",
				column: "CityId");

			migrationBuilder.CreateIndex(
				name: "IX_IPv4Informations_ContinentCodeId",
				table: "IPv4Informations",
				column: "ContinentCodeId");

			migrationBuilder.CreateIndex(
				name: "IX_IPv4Informations_ContinentNameId",
				table: "IPv4Informations",
				column: "ContinentNameId");

			migrationBuilder.CreateIndex(
				name: "IX_IPv4Informations_CountryCodeId",
				table: "IPv4Informations",
				column: "CountryCodeId");

			migrationBuilder.CreateIndex(
				name: "IX_IPv4Informations_CountryNameId",
				table: "IPv4Informations",
				column: "CountryNameId");

			migrationBuilder.CreateIndex(
				name: "IX_IPv4Informations_ISPId",
				table: "IPv4Informations",
				column: "ISPId");

			migrationBuilder.CreateIndex(
				name: "IX_IPv4Informations_PostalCodeId",
				table: "IPv4Informations",
				column: "PostalCodeId");

			migrationBuilder.CreateIndex(
				name: "IX_IPv4Informations_RegionCodeId",
				table: "IPv4Informations",
				column: "RegionCodeId");

			migrationBuilder.CreateIndex(
				name: "IX_IPv4Informations_RegionNameId",
				table: "IPv4Informations",
				column: "RegionNameId");

			migrationBuilder.CreateIndex(
				name: "IX_IPv4Informations_TimeZoneId",
				table: "IPv4Informations",
				column: "TimeZoneId");
		}
    }
}
