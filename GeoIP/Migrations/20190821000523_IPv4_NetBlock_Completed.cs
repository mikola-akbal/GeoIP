using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class IPv4_NetBlock_Completed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Completed",
                table: "IPv4NetBlocks",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IPInfoCompleted",
                table: "IPv4NetBlocks",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IPStackCompleted",
                table: "IPv4NetBlocks",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KeyCDNCompleted",
                table: "IPv4NetBlocks",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Completed",
                table: "IPv4NetBlocks");

            migrationBuilder.DropColumn(
                name: "IPInfoCompleted",
                table: "IPv4NetBlocks");

            migrationBuilder.DropColumn(
                name: "IPStackCompleted",
                table: "IPv4NetBlocks");

            migrationBuilder.DropColumn(
                name: "KeyCDNCompleted",
                table: "IPv4NetBlocks");
        }
    }
}
