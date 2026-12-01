using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eLearning_MVC.Migrations
{
    
    public partial class ReviewModerationAndFeatureImages : Migration
    {
        
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DECLARE @pk sysname;
                SELECT @pk = name FROM sys.key_constraints
                WHERE parent_object_id = OBJECT_ID(N'[dbo].[CourseReviews]') AND type = 'PK';
                IF @pk IS NOT NULL
                BEGIN
                    DECLARE @sql nvarchar(max) = N'ALTER TABLE [dbo].[CourseReviews] DROP CONSTRAINT ' + QUOTENAME(@pk);
                    EXEC sys.sp_executesql @sql;
                END;
                """);

            migrationBuilder.RenameColumn(name: "IconCssClass", table: "HomeFeatures", newName: "ImageUrl");
            migrationBuilder.AlterColumn<string>(name: "ImageUrl", table: "HomeFeatures", type: "nvarchar(300)", maxLength: 300, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(100)", oldMaxLength: 100);
            migrationBuilder.Sql("UPDATE [HomeFeatures] SET [ImageUrl] = N'/img/feature-placeholder.svg' WHERE [ImageUrl] = N'' OR [ImageUrl] LIKE N'%fa-%';");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "CourseReviews",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "CourseReviews",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseReviews",
                table: "CourseReviews",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_CourseReviews_CourseId_UserId",
                table: "CourseReviews",
                columns: new[] { "CourseId", "UserId" },
                unique: true);
        }

        
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException("Restore a database backup to roll back review moderation and feature images without losing approval or image data.");
        }
    }
}
