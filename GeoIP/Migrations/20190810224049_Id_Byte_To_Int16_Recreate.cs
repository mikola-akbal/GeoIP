using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class Id_Byte_To_Int16_Recreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<short>(
                name: "ContinentCodeId",
                table: "IPv4Informations",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "ContinentNameId",
                table: "IPv4Informations",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "CountryCodeId",
                table: "IPv4Informations",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "CountryNameId",
                table: "IPv4Informations",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "TimeZoneId",
                table: "IPv4Informations",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ContinentCodes",
                columns: table => new
                {
                    Id = table.Column<short>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Code = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContinentCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContinentNames",
                columns: table => new
                {
                    Id = table.Column<short>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContinentNames", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CountryCodes",
                columns: table => new
                {
                    Id = table.Column<short>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Code = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CountryNames",
                columns: table => new
                {
                    Id = table.Column<short>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryNames", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TimeZones",
                columns: table => new
                {
                    Id = table.Column<short>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeZones", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_IPv4Informations_ContinentCodes_ContinentCodeId",
                table: "IPv4Informations",
                column: "ContinentCodeId",
                principalTable: "ContinentCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IPv4Informations_ContinentNames_ContinentNameId",
                table: "IPv4Informations",
                column: "ContinentNameId",
                principalTable: "ContinentNames",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IPv4Informations_CountryCodes_CountryCodeId",
                table: "IPv4Informations",
                column: "CountryCodeId",
                principalTable: "CountryCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IPv4Informations_CountryNames_CountryNameId",
                table: "IPv4Informations",
                column: "CountryNameId",
                principalTable: "CountryNames",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IPv4Informations_TimeZones_TimeZoneId",
                table: "IPv4Informations",
                column: "TimeZoneId",
                principalTable: "TimeZones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IPv4Informations_ContinentCodes_ContinentCodeId",
                table: "IPv4Informations");

            migrationBuilder.DropForeignKey(
                name: "FK_IPv4Informations_ContinentNames_ContinentNameId",
                table: "IPv4Informations");

            migrationBuilder.DropForeignKey(
                name: "FK_IPv4Informations_CountryCodes_CountryCodeId",
                table: "IPv4Informations");

            migrationBuilder.DropForeignKey(
                name: "FK_IPv4Informations_CountryNames_CountryNameId",
                table: "IPv4Informations");

            migrationBuilder.DropForeignKey(
                name: "FK_IPv4Informations_TimeZones_TimeZoneId",
                table: "IPv4Informations");

            migrationBuilder.DropTable(
                name: "ContinentCodes");

            migrationBuilder.DropTable(
                name: "ContinentNames");

            migrationBuilder.DropTable(
                name: "CountryCodes");

            migrationBuilder.DropTable(
                name: "CountryNames");

            migrationBuilder.DropTable(
                name: "TimeZones");

            migrationBuilder.DropColumn(
                name: "ContinentCodeId",
                table: "IPv4Informations");

            migrationBuilder.DropColumn(
                name: "ContinentNameId",
                table: "IPv4Informations");

            migrationBuilder.DropColumn(
                name: "CountryCodeId",
                table: "IPv4Informations");

            migrationBuilder.DropColumn(
                name: "CountryNameId",
                table: "IPv4Informations");

            migrationBuilder.DropColumn(
                name: "TimeZoneId",
                table: "IPv4Informations");
        }
    }
}
