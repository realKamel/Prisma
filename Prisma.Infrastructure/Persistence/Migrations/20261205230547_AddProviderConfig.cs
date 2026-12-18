using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Prisma.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProviderConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CdnHostname",
                table: "VideoLibrary",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "PullZoneProviderId",
                table: "VideoLibrary",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CdnHostname",
                table: "VideoLibrary");

            migrationBuilder.DropColumn(
                name: "PullZoneProviderId",
                table: "VideoLibrary");
        }
    }
}
