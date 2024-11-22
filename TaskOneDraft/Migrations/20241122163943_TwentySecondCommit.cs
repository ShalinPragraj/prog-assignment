using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskOneDraft.Migrations
{
    /// <inheritdoc />
    public partial class TwentySecondCommit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "Claims",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileSize",
                table: "Claims",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileType",
                table: "Claims",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileName",
                table: "Claims");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "Claims");

            migrationBuilder.DropColumn(
                name: "FileType",
                table: "Claims");
        }
    }
}
