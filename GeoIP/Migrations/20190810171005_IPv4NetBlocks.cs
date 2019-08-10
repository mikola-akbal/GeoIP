using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class IPv4NetBlocks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "Time",
                table: "Messages",
                type: "DATETIME2(0)",
                nullable: false,
                oldClrType: typeof(DateTime));

            migrationBuilder.CreateTable(
                name: "IPv4NetBlocks",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ASN = table.Column<int>(type: "INT", nullable: false),
                    Address = table.Column<int>(type: "INT", nullable: false),
                    Mask = table.Column<byte>(nullable: false),
                    NominalCountryCode = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    Description = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    RetrieveTime = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IPv4NetBlocks", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IPv4NetBlocks_ASN",
                table: "IPv4NetBlocks",
                column: "ASN");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IPv4NetBlocks");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Time",
                table: "Messages",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)");
        }
    }
}
