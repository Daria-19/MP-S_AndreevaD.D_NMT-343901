using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Practic_MPIS_AndreevaD.D_.Migrations
{
    /// <inheritdoc />
    public partial class MigrationTableUserAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "InputDatas",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "InputDatas");
        }
    }
}
