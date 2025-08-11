using Microsoft.EntityFrameworkCore.Migrations;

namespace AuthenticationModule.Migrations
{
    public partial class authentication_module_4 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IMEI",
                table: "Users",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IMSI",
                table: "Users",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IP",
                table: "Users",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Statement",
                table: "Questions",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 100,
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IMEI",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IMSI",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IP",
                table: "Users");

            migrationBuilder.AlterColumn<string>(
                name: "Statement",
                table: "Questions",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 100);
        }
    }
}
