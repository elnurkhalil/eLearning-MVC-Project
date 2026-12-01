using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eLearning_MVC.Migrations;

public partial class RestoreFeatureIcons : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "IconCssClass",
            table: "HomeFeatures",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "fas fa-graduation-cap");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "IconCssClass", table: "HomeFeatures");
    }
}
