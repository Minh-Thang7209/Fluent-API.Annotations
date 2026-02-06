using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Free_API.Annotations.Migrations
{
    /// <inheritdoc />
    public partial class AddFilmConstraintsAndIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Film",
                type: "NVARCHAR",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<DateTime>(
                name: "AddDT",
                table: "Film",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                oldClrType: typeof(DateTime),
                oldType: "TEXT");

            migrationBuilder.CreateIndex(
                name: "IX_Film_Name",
                table: "Film",
                column: "Name",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Year",
                table: "Film",
                sql: "[Year] > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Film_Name",
                table: "Film");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Year",
                table: "Film");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Film",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTime>(
                name: "AddDT",
                table: "Film",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");
        }
    }
}
