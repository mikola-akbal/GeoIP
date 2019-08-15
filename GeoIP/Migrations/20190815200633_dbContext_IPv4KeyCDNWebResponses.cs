using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class dbContext_IPv4KeyCDNWebResponses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_KeyCDNWebResponses",
                table: "KeyCDNWebResponses");

            migrationBuilder.RenameTable(
                name: "KeyCDNWebResponses",
                newName: "IPv4KeyCDNWebResponses");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IPv4KeyCDNWebResponses",
                table: "IPv4KeyCDNWebResponses",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_IPv4KeyCDNWebResponses",
                table: "IPv4KeyCDNWebResponses");

            migrationBuilder.RenameTable(
                name: "IPv4KeyCDNWebResponses",
                newName: "KeyCDNWebResponses");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KeyCDNWebResponses",
                table: "KeyCDNWebResponses",
                column: "Id");
        }
    }
}
