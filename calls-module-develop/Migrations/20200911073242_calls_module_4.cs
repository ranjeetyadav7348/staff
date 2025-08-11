using Microsoft.EntityFrameworkCore.Migrations;

namespace CallsModule.Migrations
{
    public partial class calls_module_4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "Calls",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsGroupCall",
                table: "Calls",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Calls");

            migrationBuilder.DropColumn(
                name: "IsGroupCall",
                table: "Calls");
        }
    }
}
