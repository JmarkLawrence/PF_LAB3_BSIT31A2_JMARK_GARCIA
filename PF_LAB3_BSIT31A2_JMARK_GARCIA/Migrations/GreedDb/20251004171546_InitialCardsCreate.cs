using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PF_LAB3_BSIT31A2_JMARK_GARCIA.Migrations.GreedDb
{
    /// <inheritdoc />
    public partial class InitialCardsCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Rarity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CharacterName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CardNumber = table.Column<int>(type: "int", nullable: true),
                    AttackPower = table.Column<int>(type: "int", nullable: true),
                    DefensePower = table.Column<int>(type: "int", nullable: true),
                    SpecialAbility = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cards", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Cards",
                columns: new[] { "Id", "AttackPower", "CardNumber", "CharacterName", "DateCreated", "DateModified", "DefensePower", "Description", "ImageUrl", "Name", "Rarity", "SpecialAbility" },
                values: new object[,]
                {
                    { 1, 95, 1, "Gon Freecss", new DateTime(2025, 10, 5, 1, 15, 46, 353, DateTimeKind.Local).AddTicks(6604), null, 85, "A determined young hunter with incredible potential", "/images/gon.jpg", "Gon Freecss", "SSR", "Jajanken - Rock Paper Scissors attack" },
                    { 2, 90, 2, "Killua Zoldyck", new DateTime(2025, 10, 5, 1, 15, 46, 353, DateTimeKind.Local).AddTicks(6608), null, 90, "A skilled assassin from the Zoldyck family", "/images/killua.jpg", "Killua Zoldyck", "SSR", "Lightning Palm - Electric attack" },
                    { 3, 88, 3, "Kurapika", new DateTime(2025, 10, 5, 1, 15, 46, 353, DateTimeKind.Local).AddTicks(6611), null, 92, "A skilled hunter seeking revenge for his clan", "/images/kurapika.jpg", "Kurapika", "SSR", "Chain Jail - Binding chains" },
                    { 4, 75, 4, "Leorio Paradinight", new DateTime(2025, 10, 5, 1, 15, 46, 353, DateTimeKind.Local).AddTicks(6614), null, 80, "A medical student with a strong sense of justice", "/images/leorio.jpg", "Leorio Paradinight", "SR", "Medical Knowledge - Healing abilities" },
                    { 5, 98, 5, "Hisoka Morow", new DateTime(2025, 10, 5, 1, 15, 46, 353, DateTimeKind.Local).AddTicks(6617), null, 88, "A mysterious and powerful magician", "/images/hisoka.jpg", "Hisoka Morow", "SSR", "Bungee Gum - Elastic Nen ability" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cards");
        }
    }
}
