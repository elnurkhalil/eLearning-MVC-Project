using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eLearning_MVC.Migrations;

public partial class AddAboutHighlightsAndCourseButtonLabels : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "SecondDescription",
            table: "AboutSections",
            type: "nvarchar(3000)",
            maxLength: 3000,
            nullable: true);

        migrationBuilder.AddColumn<string>(name: "Highlight1", table: "AboutSections", type: "nvarchar(200)", maxLength: 200, nullable: true);
        migrationBuilder.AddColumn<string>(name: "Highlight2", table: "AboutSections", type: "nvarchar(200)", maxLength: 200, nullable: true);
        migrationBuilder.AddColumn<string>(name: "Highlight3", table: "AboutSections", type: "nvarchar(200)", maxLength: 200, nullable: true);
        migrationBuilder.AddColumn<string>(name: "Highlight4", table: "AboutSections", type: "nvarchar(200)", maxLength: 200, nullable: true);
        migrationBuilder.AddColumn<string>(name: "Highlight5", table: "AboutSections", type: "nvarchar(200)", maxLength: 200, nullable: true);
        migrationBuilder.AddColumn<string>(name: "Highlight6", table: "AboutSections", type: "nvarchar(200)", maxLength: 200, nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ReadMoreButtonText",
            table: "Courses",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "Read More");

        migrationBuilder.AddColumn<string>(
            name: "JoinNowButtonText",
            table: "Courses",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "Join Now");

        migrationBuilder.Sql("""
            UPDATE [AboutSections]
            SET [Highlight1] = N'Skilled Instructors',
                [Highlight2] = N'Online Classes',
                [Highlight3] = N'International Certificate',
                [Highlight4] = N'Skilled Instructors',
                [Highlight5] = N'Online Classes',
                [Highlight6] = N'International Certificate',
                [Description] = CASE
                    WHEN CHARINDEX(N'Skilled Instructors Online Classes International Certificate Skilled Instructors Online Classes International Certificate', [Description]) > 0
                    THEN RTRIM(LEFT([Description], CHARINDEX(N'Skilled Instructors Online Classes International Certificate Skilled Instructors Online Classes International Certificate', [Description]) - 1))
                    ELSE [Description]
                END;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "SecondDescription", table: "AboutSections");
        migrationBuilder.DropColumn(name: "Highlight1", table: "AboutSections");
        migrationBuilder.DropColumn(name: "Highlight2", table: "AboutSections");
        migrationBuilder.DropColumn(name: "Highlight3", table: "AboutSections");
        migrationBuilder.DropColumn(name: "Highlight4", table: "AboutSections");
        migrationBuilder.DropColumn(name: "Highlight5", table: "AboutSections");
        migrationBuilder.DropColumn(name: "Highlight6", table: "AboutSections");
        migrationBuilder.DropColumn(name: "ReadMoreButtonText", table: "Courses");
        migrationBuilder.DropColumn(name: "JoinNowButtonText", table: "Courses");
    }
}
