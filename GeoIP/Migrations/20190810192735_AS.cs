using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class AS : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ASs",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Number = table.Column<int>(type: "INT", nullable: false),
                    NominalCountryCode = table.Column<string>(type: "NVARCHAR(MAX)", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    IPCount = table.Column<long>(type: "BIGINT", nullable: false),
                    RetrieveTime = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    Domain = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    Registry = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    Type = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    Allocated = table.Column<DateTime>(type: "DATETIME2(0)", nullable: true),
                    AdditionalRetrieveTime = table.Column<DateTime>(type: "DATETIME2(0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ASs", x => x.Id);
                    table.UniqueConstraint("AK_ASs_Number", x => x.Number);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ASs");
        }
    }
}
