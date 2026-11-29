using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Comments.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRootCommentSortIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                                 CREATE INDEX IF NOT EXISTS ix_comments_roots_email_id
                                     ON public.comments ("Email", "Id")
                                     WHERE "ParentId" IS NULL;
                                 """);

            migrationBuilder.Sql("""
                                 CREATE INDEX IF NOT EXISTS ix_comments_roots_username_id
                                     ON public.comments ("UserName", "Id")
                                     WHERE "ParentId" IS NULL;
                                 """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_comments_roots_email_id",
                table: "comments");

            migrationBuilder.DropIndex(
                name: "ix_comments_roots_username_id",
                table: "comments");
        }
    }
}
