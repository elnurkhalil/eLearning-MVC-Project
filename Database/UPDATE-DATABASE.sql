BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129204719_ReviewModerationAndFeatureImages'
)
BEGIN
    DECLARE @pk sysname;
    SELECT @pk = name FROM sys.key_constraints
    WHERE parent_object_id = OBJECT_ID(N'[dbo].[CourseReviews]') AND type = 'PK';
    IF @pk IS NOT NULL
    BEGIN
        DECLARE @sql nvarchar(max) = N'ALTER TABLE [dbo].[CourseReviews] DROP CONSTRAINT ' + QUOTENAME(@pk);
        EXEC sys.sp_executesql @sql;
    END;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129204719_ReviewModerationAndFeatureImages'
)
BEGIN
    EXEC sp_rename N'[HomeFeatures].[IconCssClass]', N'ImageUrl', N'COLUMN';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129204719_ReviewModerationAndFeatureImages'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[HomeFeatures]') AND [c].[name] = N'ImageUrl');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [HomeFeatures] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [HomeFeatures] ALTER COLUMN [ImageUrl] nvarchar(300) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129204719_ReviewModerationAndFeatureImages'
)
BEGIN
    UPDATE [HomeFeatures] SET [ImageUrl] = N'/img/feature-placeholder.svg' WHERE [ImageUrl] = N'' OR [ImageUrl] LIKE N'%fa-%';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129204719_ReviewModerationAndFeatureImages'
)
BEGIN
    ALTER TABLE [CourseReviews] ADD [Id] int NOT NULL IDENTITY;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129204719_ReviewModerationAndFeatureImages'
)
BEGIN
    ALTER TABLE [CourseReviews] ADD [IsApproved] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129204719_ReviewModerationAndFeatureImages'
)
BEGIN
    ALTER TABLE [CourseReviews] ADD CONSTRAINT [PK_CourseReviews] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129204719_ReviewModerationAndFeatureImages'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CourseReviews_CourseId_UserId] ON [CourseReviews] ([CourseId], [UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129204719_ReviewModerationAndFeatureImages'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261129204719_ReviewModerationAndFeatureImages', N'8.0.34');
END;
GO

COMMIT;
GO

