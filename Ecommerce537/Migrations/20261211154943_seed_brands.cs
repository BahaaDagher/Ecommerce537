using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce537.Migrations;

/// <inheritdoc />
public partial class _20261211154943_seed_brands : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("insert into Brands (name, description, status) values ('Apple', 'Etiam faucibus cursus urna.', 1);insert into Brands (name, description, status) values ('Samung', 'Vestibulum quam sapien, varius ut, blandit non, interdum in, ante.', 1);insert into Brands (name, description, status) values ('Oppo', 'Nulla nisl.', 1);insert into Brands (name, description, status) values ('Dell', 'Vestibulum ante ipsum primis in faucibus orcius dolor vel est.', 1);insert into Brands (name, description, status) values ('HP', 'Integer ac leo.', 0);");

    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("delete from Brands");

    }
}
