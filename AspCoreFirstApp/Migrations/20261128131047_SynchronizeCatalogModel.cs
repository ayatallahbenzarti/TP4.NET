using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspCoreFirstApp.Migrations
{
    public partial class SynchronizeCatalogModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM [dbo].[Genres] WHERE [Name] = N'Science-fiction')
                BEGIN
                    INSERT INTO [dbo].[Genres] ([Name]) VALUES (N'Science-fiction');
                END;

                INSERT INTO [dbo].[Movies] ([Name], [GenreId], [IsAvailable])
                SELECT seed.[MovieName], genre.[Id], 1
                FROM (VALUES
                    (N'Gladiator', N'Action'),
                    (N'Inception', N'Science-fiction'),
                    (N'Interstellar', N'Science-fiction')
                ) AS seed ([MovieName], [GenreName])
                CROSS APPLY (
                    SELECT TOP (1) [Id]
                    FROM [dbo].[Genres]
                    WHERE [Name] = seed.[GenreName]
                    ORDER BY [Id]
                ) AS genre
                WHERE NOT EXISTS (
                    SELECT 1 FROM [dbo].[Movies] WHERE [Name] = seed.[MovieName]
                );
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Keep catalog data because matching rows may predate this migration.
        }
    }
}
