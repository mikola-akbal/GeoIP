using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class IPv4Information : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IPv4Informations",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Address = table.Column<int>(type: "INT", nullable: false),
                    Source = table.Column<byte>(nullable: false),
                    RetrieveTime = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    ASN = table.Column<int>(type: "INT", nullable: true),
                    ISPId = table.Column<short>(nullable: true),
                    ContinentCodeId = table.Column<byte>(nullable: true),
                    ContinentNameId = table.Column<byte>(nullable: true),
                    CountryCodeId = table.Column<byte>(nullable: true),
                    CountryNameId = table.Column<byte>(nullable: true),
                    RegionCodeId = table.Column<short>(nullable: true),
                    RegionNameId = table.Column<short>(nullable: true),
                    CityId = table.Column<short>(nullable: true),
                    PostalCodeId = table.Column<short>(nullable: true),
                    TimeZoneId = table.Column<byte>(nullable: true),
                    Latitude = table.Column<float>(nullable: true),
                    Longitude = table.Column<float>(nullable: true),
                    Domain = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IPv4Informations", x => x.Id);
                    table.UniqueConstraint("AK_IPv4Informations_Address_Source", x => new { x.Address, x.Source });
                    table.ForeignKey(
                        name: "FK_IPv4Informations_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IPv4Informations_ContinentCodes_ContinentCodeId",
                        column: x => x.ContinentCodeId,
                        principalTable: "ContinentCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IPv4Informations_ContinentNames_ContinentNameId",
                        column: x => x.ContinentNameId,
                        principalTable: "ContinentNames",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IPv4Informations_CountryCodes_CountryCodeId",
                        column: x => x.CountryCodeId,
                        principalTable: "CountryCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IPv4Informations_CountryNames_CountryNameId",
                        column: x => x.CountryNameId,
                        principalTable: "CountryNames",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IPv4Informations_ISPs_ISPId",
                        column: x => x.ISPId,
                        principalTable: "ISPs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IPv4Informations_PostalCodes_PostalCodeId",
                        column: x => x.PostalCodeId,
                        principalTable: "PostalCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IPv4Informations_RegionCodes_RegionCodeId",
                        column: x => x.RegionCodeId,
                        principalTable: "RegionCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IPv4Informations_RegionNames_RegionNameId",
                        column: x => x.RegionNameId,
                        principalTable: "RegionNames",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IPv4Informations_TimeZones_TimeZoneId",
                        column: x => x.TimeZoneId,
                        principalTable: "TimeZones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IPv4Informations_Address",
                table: "IPv4Informations",
                column: "Address");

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
                name: "IX_IPv4Informations_Source",
                table: "IPv4Informations",
                column: "Source");

            migrationBuilder.CreateIndex(
                name: "IX_IPv4Informations_TimeZoneId",
                table: "IPv4Informations",
                column: "TimeZoneId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IPv4Informations");
        }
    }
}
