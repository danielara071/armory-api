using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Armory.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWeapons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "weapons",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    rarity_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_weapons", x => x.id);
                    table.ForeignKey(
                        name: "FK_weapons_rarities_rarity_id",
                        column: x => x.rarity_id,
                        principalSchema: "public",
                        principalTable: "rarities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "weapon_classes",
                schema: "public",
                columns: table => new
                {
                    weapon_id = table.Column<int>(type: "integer", nullable: false),
                    class_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_weapon_classes", x => new { x.weapon_id, x.class_id });
                    table.ForeignKey(
                        name: "FK_weapon_classes_classes_class_id",
                        column: x => x.class_id,
                        principalSchema: "public",
                        principalTable: "classes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_weapon_classes_weapons_weapon_id",
                        column: x => x.weapon_id,
                        principalSchema: "public",
                        principalTable: "weapons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_weapon_classes_class_id",
                schema: "public",
                table: "weapon_classes",
                column: "class_id");

            migrationBuilder.CreateIndex(
                name: "IX_weapons_name",
                schema: "public",
                table: "weapons",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_weapons_rarity_id",
                schema: "public",
                table: "weapons",
                column: "rarity_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "weapon_classes",
                schema: "public");

            migrationBuilder.DropTable(
                name: "weapons",
                schema: "public");
        }
    }
}
