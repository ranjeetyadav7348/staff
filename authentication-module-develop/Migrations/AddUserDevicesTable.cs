using Microsoft.EntityFrameworkCore.Migrations;

namespace AuthenticationModule.Migrations
{
    public partial class AddUserDevicesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserDevices",
                columns: table => new
                {
                    Id = table.Column<System.Guid>(nullable: false),
                    UserId = table.Column<int>(nullable: false),
                    FcmToken = table.Column<string>(maxLength: 500, nullable: false),
                    Platform = table.Column<string>(maxLength: 20, nullable: false),
                    LastSeenAt = table.Column<System.DateTime>(nullable: true),
                    CreatedAt = table.Column<System.DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDevices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserDevices_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.UniqueConstraint("UK_UniqueToken", x => x.FcmToken);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserDevices_UserId",
                table: "UserDevices",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserDevices");
        }
    }
}
