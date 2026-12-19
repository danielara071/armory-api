using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Armory.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialRarities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "rarities",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    min_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    max_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    max_classes = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rarities", x => x.id);
                });

            migrationBuilder.InsertData(
                schema: "public",
                table: "rarities",
                columns: new[] { "id", "max_classes", "max_price", "min_price", "name" },
                values: new object[,]
                {
                    { 1, null, 100.00m, 1.00m, "Común" },
                    { 2, null, 500.00m, 100.01m, "Rara" },
                    { 3, null, 2000.00m, 500.01m, "Épica" },
                    { 4, 1, 10000.00m, 2000.01m, "Legendaria" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_rarities_name",
                schema: "public",
                table: "rarities",
                column: "name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "rarities",
                schema: "public");
        }
    }
}
