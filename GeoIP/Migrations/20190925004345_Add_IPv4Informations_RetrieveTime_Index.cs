using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class Add_IPv4Informations_RetrieveTime_Index : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_IPv4Informations_RetrieveTime",
                table: "IPv4Informations",
                column: "RetrieveTime");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_IPv4Informations_RetrieveTime",
                table: "IPv4Informations");
        }
    }
}
