using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AuthenticationModule.Migrations
{
    public partial class authentication_module_5 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Password",
                table: "Changes");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Changes");

            migrationBuilder.DropColumn(
                name: "PasswordSalt",
                table: "Changes");

            migrationBuilder.DropColumn(
                name: "SecurityAnswer",
                table: "Changes");

            migrationBuilder.DropColumn(
                name: "SecurityQuestion",
                table: "Changes");

            migrationBuilder.DropColumn(
                name: "Terms",
                table: "Changes");

            migrationBuilder.DropColumn(
                name: "Username",
                table: "Changes");

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "Changes",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Changes",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Changes",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Contact",
                table: "Changes",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Changes",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Changes");

            migrationBuilder.AlterColumn<string>(
                name: "Reason",
                table: "Changes",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Changes",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Changes",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Contact",
                table: "Changes",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 20);

            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "Changes",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "PasswordHash",
                table: "Changes",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "PasswordSalt",
                table: "Changes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecurityAnswer",
                table: "Changes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecurityQuestion",
                table: "Changes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Terms",
                table: "Changes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "Changes",
                nullable: true);
        }
    }
}
