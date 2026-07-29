using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VillagersRequired.Migrations
{
    /// <inheritdoc />
    public partial class SeedGameData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8375357a-1c23-48c0-ac0a-152126885644", "AQAAAAIAAYagAAAAEOn4nSAXIivPyFwcwdEy1TkIcmVIViX0/2hwXlgcHQAKankpwuMfAgebFMDZUPrqOQ==", "c72162dd-314d-48e9-85c2-7b3d5346631e" });

            migrationBuilder.InsertData(
                table: "Civilizations",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 2, "Armenians" },
                    { 3, "Aztecs" },
                    { 4, "Berbers" },
                    { 5, "Bengalis" },
                    { 6, "Bohemians" },
                    { 7, "Bulgarians" },
                    { 8, "Burmese" },
                    { 9, "Britons" },
                    { 10, "Burgundians" },
                    { 11, "Byzantines" },
                    { 12, "Celts" },
                    { 13, "Chinese" },
                    { 14, "Cumans" },
                    { 15, "Dravidians" },
                    { 16, "Ethiopians" },
                    { 17, "Franks" },
                    { 18, "Georgians" },
                    { 19, "Goths" },
                    { 20, "Gurjaras" },
                    { 21, "Hindustanis" },
                    { 22, "Huns" },
                    { 23, "Incas" },
                    { 24, "Italians" },
                    { 25, "Japanese" },
                    { 26, "Jurchens" },
                    { 27, "Khitans" },
                    { 28, "Khmer" },
                    { 29, "Koreans" },
                    { 30, "Lithuanians" },
                    { 31, "Magyars" },
                    { 32, "Malay" },
                    { 33, "Mapuche" },
                    { 34, "Malians" },
                    { 35, "Mayans" },
                    { 36, "Mongols" },
                    { 37, "Muisca" },
                    { 38, "Persians" },
                    { 39, "Poles" },
                    { 40, "Portuguese" },
                    { 41, "Romans" },
                    { 42, "Shu" },
                    { 43, "Saracens" },
                    { 44, "Spanish" },
                    { 45, "Sicilians" },
                    { 46, "Slavs" },
                    { 47, "Tatars" },
                    { 48, "Teutons" },
                    { 49, "Turks" },
                    { 50, "Tupi" },
                    { 51, "Vikings" },
                    { 52, "Vietnamese" },
                    { 53, "Wei" },
                    { 54, "Wu" }
                });

            migrationBuilder.UpdateData(
                table: "UnitCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Basic");

            migrationBuilder.InsertData(
                table: "UnitCategories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 2, "Infantry" },
                    { 3, "Archers" },
                    { 4, "Cavalry" },
                    { 5, "Monks" },
                    { 6, "Siege" },
                    { 7, "Unique" },
                    { 8, "Ships" }
                });

            migrationBuilder.UpdateData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "GoldCost", "Name", "TrainTimeSeconds" },
                values: new object[] { 0, "Villager", 25 });

            migrationBuilder.InsertData(
                table: "Units",
                columns: new[] { "Id", "FoodCost", "GoldCost", "Name", "TrainTimeSeconds", "UnitCategoryId", "WoodCost" },
                values: new object[,]
                {
                    { 2, 0, 50, "Trade Cart", 51, 1, 100 },
                    { 3, 0, 0, "Fishing Ship", 40, 1, 75 },
                    { 4, 50, 20, "Militia", 21, 2, 0 },
                    { 5, 45, 25, "Champi Scout", 42, 2, 0 },
                    { 6, 35, 0, "Spearman", 22, 2, 25 },
                    { 7, 20, 50, "Eagle Scout", 50, 2, 0 },
                    { 8, 0, 45, "Fire Lancer", 32, 2, 40 },
                    { 9, 50, 35, "Condottiero", 18, 2, 0 },
                    { 10, 30, 25, "Flemish Militia", 14, 2, 0 },
                    { 11, 30, 60, "Ibirapema Warrior", 24, 2, 0 },
                    { 12, 45, 50, "Jian Swordsman", 35, 2, 0 },
                    { 13, 70, 45, "Temple Guard", 28, 2, 0 },
                    { 14, 0, 45, "Archer", 35, 3, 25 },
                    { 15, 25, 0, "Skirmisher", 26, 3, 35 },
                    { 16, 0, 50, "Bolas Rider", 34, 3, 45 },
                    { 17, 0, 60, "Cavalry Archer", 37, 3, 40 },
                    { 18, 60, 80, "Elephant Archer", 32, 3, 0 },
                    { 19, 45, 50, "Hand Cannoneer", 34, 3, 0 },
                    { 20, 50, 0, "Slinger", 25, 3, 25 },
                    { 21, 40, 0, "Genitour", 25, 3, 35 },
                    { 22, 0, 25, "Xianbei Raider", 26, 3, 60 },
                    { 23, 35, 65, "Grenadier", 34, 3, 0 },
                    { 24, 80, 0, "Scout Cavalry", 30, 4, 0 },
                    { 25, 60, 75, "Knight", 30, 4, 0 },
                    { 26, 55, 60, "Camel Scout", 22, 4, 0 },
                    { 27, 70, 40, "Steppe Lancer", 24, 4, 0 },
                    { 28, 100, 70, "Battle Elephant", 24, 4, 0 },
                    { 29, 65, 65, "Hei Guang Cavalry", 28, 4, 0 },
                    { 30, 70, 30, "Shrivamsha Rider", 20, 4, 0 },
                    { 31, 60, 75, "Xolotl Warrior", 30, 4, 0 },
                    { 32, 0, 100, "Monk", 51, 5, 0 },
                    { 33, 0, 100, "Missionary", 51, 5, 0 },
                    { 34, 30, 50, "Warrior Priest", 30, 5, 0 },
                    { 35, 0, 75, "Battering Ram", 36, 6, 160 },
                    { 36, 120, 95, "Armored Elephant", 36, 6, 0 },
                    { 37, 0, 135, "Mangonel", 46, 6, 160 },
                    { 38, 0, 155, "Rocket Cart", 40, 6, 130 },
                    { 39, 0, 75, "Scorpion", 30, 6, 75 },
                    { 40, 0, 225, "Bombard Cannon", 56, 6, 225 },
                    { 41, 0, 120, "Siege Tower", 36, 6, 100 },
                    { 42, 0, 210, "Traction Trebuchet", 70, 6, 175 },
                    { 43, 65, 90, "War Chariot", 28, 6, 0 },
                    { 44, 175, 175, "Mounted Trebuchet", 46, 6, 0 },
                    { 45, 75, 30, "Flaming Camel", 30, 6, 0 },
                    { 46, 0, 200, "Trebuchet", 50, 7, 200 },
                    { 47, 65, 20, "Petard", 25, 7, 0 },
                    { 48, 0, 60, "Arambai", 18, 7, 75 },
                    { 49, 100, 80, "Ballista Elephant", 25, 7, 0 },
                    { 50, 65, 20, "Berserk", 14, 7, 0 },
                    { 51, 0, 45, "Blackwood Archer", 18, 7, 35 },
                    { 52, 60, 70, "Boyar", 15, 7, 0 },
                    { 53, 0, 60, "Camel Archer", 25, 7, 50 },
                    { 54, 70, 75, "Cataphract", 20, 7, 0 },
                    { 55, 75, 85, "Centurion", 24, 7, 0 },
                    { 56, 65, 30, "Chakram Thrower", 15, 7, 0 },
                    { 57, 0, 35, "Chu Ko Nu", 16, 7, 40 },
                    { 58, 70, 60, "Conquistador", 24, 7, 0 },
                    { 59, 0, 45, "Composite Bowman", 12, 7, 35 },
                    { 60, 55, 55, "Coustillier", 15, 7, 0 },
                    { 61, 0, 45, "Fire Archer", 17, 7, 45 },
                    { 62, 50, 40, "Gbeto", 17, 7, 0 },
                    { 63, 0, 40, "Genoese Crossbowman", 14, 7, 45 },
                    { 64, 30, 45, "Ghulam", 12, 7, 0 },
                    { 65, 0, 60, "Guecha Warrior", 17, 7, 50 },
                    { 66, 0, 70, "Hussite Wagon", 30, 7, 110 },
                    { 67, 75, 35, "Huskarl", 16, 7, 0 },
                    { 68, 80, 55, "Iron Pagoda", 14, 7, 0 },
                    { 69, 60, 30, "Jaguar Warrior", 12, 7, 0 },
                    { 70, 60, 55, "Janissary", 17, 7, 0 },
                    { 71, 70, 30, "Kamayuk", 10, 7, 0 },
                    { 72, 25, 15, "Karambit Warrior", 6, 7, 0 },
                    { 73, 60, 40, "Keshik", 17, 7, 0 },
                    { 74, 0, 35, "Kipchak", 20, 7, 60 },
                    { 75, 65, 40, "Kona", 14, 7, 0 },
                    { 76, 60, 70, "Konnik", 16, 7, 0 },
                    { 77, 70, 50, "Leitis", 20, 7, 0 },
                    { 78, 40, 40, "Liao Dao", 12, 7, 0 },
                    { 79, 0, 40, "Longbowman", 18, 7, 35 },
                    { 80, 35, 45, "Magyar Huszar", 12, 7, 0 },
                    { 81, 55, 85, "Mameluke", 23, 7, 0 },
                    { 82, 0, 65, "Mangudai", 26, 7, 55 },
                    { 83, 60, 45, "Monaspa", 14, 7, 0 },
                    { 84, 55, 20, "Obuch", 12, 7, 0 },
                    { 85, 0, 70, "Organ Gun", 25, 7, 80 },
                    { 86, 0, 55, "Plumed Archer", 16, 7, 55 },
                    { 87, 0, 60, "Ratha", 20, 7, 60 },
                    { 88, 0, 45, "Rattan Archer", 16, 7, 50 },
                    { 89, 45, 30, "Samurai", 9, 7, 0 },
                    { 90, 55, 25, "Serjeant", 16, 7, 0 },
                    { 91, 50, 30, "Shotel Warrior", 8, 7, 0 },
                    { 92, 60, 60, "Tarkan", 14, 7, 0 },
                    { 93, 85, 30, "Teutonic Knight", 12, 7, 0 },
                    { 94, 55, 25, "Throwing Axeman", 13, 7, 0 },
                    { 95, 60, 80, "Tiger Cavalry", 18, 7, 0 },
                    { 96, 65, 20, "Urumi Swordsman", 9, 7, 0 },
                    { 97, 170, 85, "War Elephant", 25, 7, 0 },
                    { 98, 0, 60, "War Wagon", 21, 7, 200 },
                    { 99, 60, 15, "White Feather Guard", 11, 7, 0 },
                    { 100, 70, 25, "Woad Raider", 10, 7, 0 },
                    { 101, 0, 45, "Fire Galley", 65, 8, 75 },
                    { 102, 0, 30, "Galley", 60, 8, 90 },
                    { 103, 0, 50, "Demolition Raft", 45, 8, 70 },
                    { 104, 0, 0, "Transport Ship", 46, 8, 125 },
                    { 105, 0, 150, "Cannon Galleon", 46, 8, 200 },
                    { 106, 0, 150, "Dromon", 65, 8, 175 },
                    { 107, 0, 40, "Caravel", 25, 8, 90 },
                    { 108, 0, 50, "Longboat", 25, 8, 100 },
                    { 109, 0, 60, "Thirisadai", 40, 8, 180 },
                    { 110, 0, 225, "Lou Chuan", 60, 8, 250 },
                    { 111, 0, 180, "Turtle Ship", 50, 8, 190 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Civilizations",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "UnitCategories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "UnitCategories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "UnitCategories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "UnitCategories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "UnitCategories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "UnitCategories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "UnitCategories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5ff7e9fd-4dbf-4192-a946-6ba4f64a547b", "AQAAAAIAAYagAAAAEPC2rMFYCOklQaaCPOE78Eg7o6Oedt0SaUnE6AuY2wzbhG+28Wv4aLVzKI9N6309FQ==", "257f2a6e-c910-4f25-b11d-9441862d820b" });

            migrationBuilder.UpdateData(
                table: "UnitCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Infantry");

            migrationBuilder.UpdateData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "GoldCost", "Name", "TrainTimeSeconds" },
                values: new object[] { 20, "Militia", 21 });
        }
    }
}
