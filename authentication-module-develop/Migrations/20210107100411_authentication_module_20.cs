using Microsoft.EntityFrameworkCore.Migrations;

namespace AuthenticationModule.Migrations
{
    public partial class authentication_module_20 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MODEL",
                table: "DeviceIdentifications",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NETWORK",
                table: "DeviceIdentifications",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MODEL",
                table: "DeviceIdentifications");

            migrationBuilder.DropColumn(
                name: "NETWORK",
                table: "DeviceIdentifications");
        }
    }
}
