using Microsoft.EntityFrameworkCore.Migrations;

namespace CallsModule.Migrations
{
    public partial class calls_module_3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CallType",
                table: "Calls",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CallType",
                table: "Calls");
        }
    }
}
