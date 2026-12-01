using Microsoft.EntityFrameworkCore.Migrations;
namespace eLearning_MVC.Migrations;
public partial class AddCourseReviews : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>("PhotoUrl", "AspNetUsers", nullable: true);
        migrationBuilder.Sql("""
            CREATE TABLE CourseReviews (
                CourseId int NOT NULL REFERENCES Courses(Id) ON DELETE CASCADE,
                UserId nvarchar(450) NOT NULL REFERENCES AspNetUsers(Id) ON DELETE CASCADE,
                Stars int NOT NULL CHECK (Stars BETWEEN 1 AND 5),
                Message nvarchar(max) NOT NULL,
                PRIMARY KEY (CourseId, UserId)
            );
            CREATE INDEX IX_CourseReviews_UserId ON CourseReviews(UserId);
            """);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("CourseReviews");
        migrationBuilder.DropColumn("PhotoUrl", "AspNetUsers");
    }
}
