using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce537.Migrations;

/// <inheritdoc />
public partial class _20261218162646_add_logo_to_brand_table : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Logo",
            table: "Brands",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Logo",
            table: "Brands");
    }
}
