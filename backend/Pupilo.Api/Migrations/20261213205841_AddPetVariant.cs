using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pupilo.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPetVariant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Variant",
                table: "Pets",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                defaultValue: "a");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Variant",
                table: "Pets");
        }
    }
}
