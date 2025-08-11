using Microsoft.EntityFrameworkCore.Migrations;

namespace AuthenticationModule.Migrations
{
    public partial class authentication_module_21 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SIM",
                table: "DeviceIdentifications");

            migrationBuilder.DropColumn(
                name: "latitude",
                table: "DeviceIdentifications");

            migrationBuilder.DropColumn(
                name: "longitude",
                table: "DeviceIdentifications");

            migrationBuilder.RenameColumn(
                name: "UDID",
                table: "DeviceIdentifications",
                newName: "MANUFACTURER");

            migrationBuilder.AddColumn<string>(
                name: "DeviceMenufacturer",
                table: "Users",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceMenufacturer",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "MANUFACTURER",
                table: "DeviceIdentifications",
                newName: "UDID");

            migrationBuilder.AddColumn<string>(
                name: "SIM",
                table: "DeviceIdentifications",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "latitude",
                table: "DeviceIdentifications",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "longitude",
                table: "DeviceIdentifications",
                nullable: false,
                defaultValue: 0f);
        }
    }
}
