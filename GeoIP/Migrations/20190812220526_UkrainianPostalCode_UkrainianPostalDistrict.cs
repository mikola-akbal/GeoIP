using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class UkrainianPostalCode_UkrainianPostalDistrict : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UkrainianPostalCodes",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Code = table.Column<string>(maxLength: 5, nullable: false),
                    Region = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    District = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true),
                    City = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UkrainianPostalCodes", x => x.Id);
                    table.UniqueConstraint("AK_UkrainianPostalCodes_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "UkrainianPostalDistricts",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CodeBegin = table.Column<int>(type: "INT", nullable: false),
                    CodeEnd = table.Column<int>(type: "INT", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR(MAX)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UkrainianPostalDistricts", x => x.Id);
                    table.UniqueConstraint("AK_UkrainianPostalDistricts_CodeBegin", x => x.CodeBegin);
                    table.UniqueConstraint("AK_UkrainianPostalDistricts_CodeEnd", x => x.CodeEnd);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UkrainianPostalCodes_Code",
                table: "UkrainianPostalCodes",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_UkrainianPostalDistricts_CodeBegin",
                table: "UkrainianPostalDistricts",
                column: "CodeBegin");

            migrationBuilder.CreateIndex(
                name: "IX_UkrainianPostalDistricts_CodeEnd",
                table: "UkrainianPostalDistricts",
                column: "CodeEnd");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UkrainianPostalCodes");

            migrationBuilder.DropTable(
                name: "UkrainianPostalDistricts");
        }
    }
}
