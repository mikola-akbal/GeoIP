using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class Drop_Caches : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Caches");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Caches",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Content = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    Time = table.Column<DateTime>(type: "DATETIME2(0)", nullable: false),
                    URL = table.Column<string>(maxLength: 900, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Caches", x => x.Id);
                    table.UniqueConstraint("AK_Caches_URL", x => x.URL);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Caches_URL",
                table: "Caches",
                column: "URL");
        }
    }
}
