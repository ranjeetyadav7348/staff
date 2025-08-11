using Microsoft.EntityFrameworkCore.Migrations;

namespace AuthenticationModule.Migrations
{
    public partial class authentication_module_7 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AlternateKey_Contact",
                table: "Users");

            migrationBuilder.DropUniqueConstraint(
                name: "AlternateKey_Email",
                table: "Users");

            migrationBuilder.DropUniqueConstraint(
                name: "AlternateKey_Username",
                table: "Users");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AlternateKey_Contact",
                table: "Users",
                column: "Contact");

            migrationBuilder.AddUniqueConstraint(
                name: "AlternateKey_Email",
                table: "Users",
                column: "Email");

            migrationBuilder.AddUniqueConstraint(
                name: "AlternateKey_Username",
                table: "Users",
                column: "Username");
        }
    }
}
