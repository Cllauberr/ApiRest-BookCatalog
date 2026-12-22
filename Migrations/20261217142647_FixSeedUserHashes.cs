using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api_rest.Migrations
{
    public partial class FixSeedUserHashes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException(
                "The previous seeded password hashes were removed. Restore a verified backup instead.");
        }
    }
}
