using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AuthenticationModule.Migrations
{
    public partial class authentication_module_17 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeviceModel",
                table: "Users",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalIP",
                table: "Users",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NetworkProvider",
                table: "Users",
                maxLength: 50,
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

            migrationBuilder.CreateTable(
                name: "RemovedPermissions",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(nullable: false),
                    PermissionId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RemovedPermissions", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RemovedPermissions");

            migrationBuilder.DropColumn(
                name: "DeviceModel",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LocalIP",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "NetworkProvider",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "latitude",
                table: "DeviceIdentifications");

            migrationBuilder.DropColumn(
                name: "longitude",
                table: "DeviceIdentifications");
        }
    }
}
