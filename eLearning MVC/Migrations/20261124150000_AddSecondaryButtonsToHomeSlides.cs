using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eLearning_MVC.Migrations;

public partial class AddSecondaryButtonsToHomeSlides : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "SecondaryButtonText",
            table: "HomeSlides",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "SecondaryButtonUrl",
            table: "HomeSlides",
            type: "nvarchar(300)",
            maxLength: 300,
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE [HomeSlides]
            SET [SecondaryButtonText] = N'Join Now',
                [SecondaryButtonUrl] = N'/Account/Register'
            WHERE [SecondaryButtonText] IS NULL
              AND [SecondaryButtonUrl] IS NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "SecondaryButtonText",
            table: "HomeSlides");

        migrationBuilder.DropColumn(
            name: "SecondaryButtonUrl",
            table: "HomeSlides");
    }
}
