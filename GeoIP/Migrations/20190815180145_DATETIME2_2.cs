using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GeoIP.Migrations
{
    public partial class DATETIME2_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "RetrieveTime",
                table: "IPv4NetBlocks",
                type: "DATETIME2(2)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RetrieveTime",
                table: "IPv4Informations",
                type: "DATETIME2(2)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RetrieveTime",
                table: "ASs",
                type: "DATETIME2(2)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Allocated",
                table: "ASs",
                type: "DATETIME2(2)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(0)",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "RetrieveTime",
                table: "IPv4NetBlocks",
                type: "DATETIME2(0)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(2)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RetrieveTime",
                table: "IPv4Informations",
                type: "DATETIME2(0)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(2)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RetrieveTime",
                table: "ASs",
                type: "DATETIME2(0)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(2)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Allocated",
                table: "ASs",
                type: "DATETIME2(0)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "DATETIME2(2)",
                oldNullable: true);
        }
    }
}
