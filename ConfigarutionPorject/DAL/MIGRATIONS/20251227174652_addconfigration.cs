using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConfigarutionPorject.DAL.MIGRATIONS
{
    /// <inheritdoc />
    public partial class addconfigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categorys",
                type: "nvarchar(440)",
                maxLength: 440,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(340)",
                oldMaxLength: 340);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categorys",
                type: "nvarchar(340)",
                maxLength: 340,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(440)",
                oldMaxLength: 440);
        }
    }
}
