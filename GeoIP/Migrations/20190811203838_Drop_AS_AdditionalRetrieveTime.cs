using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class Drop_AS_AdditionalRetrieveTime : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdditionalRetrieveTime",
                table: "ASs");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AdditionalRetrieveTime",
                table: "ASs",
                type: "DATETIME2(0)",
                nullable: true);
        }
    }
}
