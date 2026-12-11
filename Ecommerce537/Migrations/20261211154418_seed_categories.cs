using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce537.Migrations;

/// <inheritdoc />
public partial class _20261211154418_seed_categories : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("insert into Categories (name, description, status) values ('Mobiles', 'Donec semper sapien a libero.', 1);insert into Categories (name, description, status) values ('Laptops', 'Nulla ac enim.', 0);insert into Categories (name, description, status) values ('Tablets', 'Integer aliquet, massa id lobortis convallis,i.', 1);insert into Categories (name, description, status) values ('Cameras', 'Praesent blandit lacinia erat.', 0);insert into Categories (name, description, status) values ('Accessories', 'In hac habitasse platea dictumst.', 0);"); 
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("delete from Categories");

    }
}
