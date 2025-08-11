using Microsoft.EntityFrameworkCore.Migrations;

namespace AuthenticationModule.Migrations
{
    public partial class authentication_module_10 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Changes");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Changes");

            migrationBuilder.AddColumn<string>(
                name: "Contact",
                table: "Changes",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Changes",
                maxLength: 40,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Contact",
                table: "Changes");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Changes");

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Changes",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Changes",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
