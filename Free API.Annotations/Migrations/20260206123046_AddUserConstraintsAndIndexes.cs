using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Free_API.Annotations.Migrations
{
    /// <inheritdoc />
    public partial class AddUserConstraintsAndIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "User",
                type: "NVARCHAR",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_UserName",
                table: "User",
                column: "UserName",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Email",
                table: "User",
                sql: "[Email] LIKE '%@%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_User_UserName",
                table: "User",
                sql: "length(UserName) > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_User_Email",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_UserName",
                table: "User");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Email",
                table: "User");

            migrationBuilder.DropCheckConstraint(
                name: "CK_User_UserName",
                table: "User");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "User",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR",
                oldMaxLength: 50);
        }
    }
}
