using Microsoft.EntityFrameworkCore.Migrations;
namespace eLearning_MVC.Migrations;
public partial class HighlightsAndDecimalScores : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE AboutHighlight (Id int IDENTITY PRIMARY KEY, AboutSectionId int NOT NULL REFERENCES AboutSections(Id) ON DELETE CASCADE, SortOrder int NOT NULL, Text nvarchar(max) NOT NULL);
            CREATE INDEX IX_AboutHighlight_AboutSectionId ON AboutHighlight(AboutSectionId);
            INSERT INTO AboutHighlight(AboutSectionId, SortOrder, Text)
            SELECT a.Id,v.n,v.t FROM AboutSections a CROSS APPLY (VALUES (1,Highlight1),(2,Highlight2),(3,Highlight3),(4,Highlight4),(5,Highlight5),(6,Highlight6)) v(n,t)
            WHERE NULLIF(TRIM(v.t),'') IS NOT NULL;
            ALTER TABLE AboutSections DROP COLUMN Highlight1,Highlight2,Highlight3,Highlight4,Highlight5,Highlight6;
            DECLARE @constraint sysname;
            SELECT @constraint=name FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('CourseReviews') AND definition LIKE '%Stars%';
            IF @constraint IS NOT NULL EXEC('ALTER TABLE CourseReviews DROP CONSTRAINT '+@constraint);
            ALTER TABLE CourseReviews ALTER COLUMN Stars decimal(3,2) NOT NULL;
            ALTER TABLE CourseReviews ADD CONSTRAINT CK_CourseReviews_Stars CHECK(Stars BETWEEN 1 AND 5);
            """);
    }
    protected override void Down(MigrationBuilder migrationBuilder) =>
        throw new NotSupportedException("Restore a backup to preserve decimal ratings and additional highlights.");
}
