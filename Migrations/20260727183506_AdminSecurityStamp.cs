using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VillagersRequired.Migrations
{
    /// <inheritdoc />
    public partial class AdminSecurityStamp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
                columns: new[] { "ConcurrencyStamp", "EmailConfirmed", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9b4d2c7e-1f3a-4e5b-8c6d-2a1b3c4d5e6f", true, "ADMINA@STRATOR.COMX", "ADMINISTRATOR", "AQAAAAIAAYagAAAAEGnNGfDZ0nJIwdl2FPyK2gSKh+9SdirW4/9uQFv/TBrn/3Q+q9XLdt1WbvN/tmt3Sg==", "6f9619ff-8b86-d011-b42d-00c04fc964ff" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
                columns: new[] { "ConcurrencyStamp", "EmailConfirmed", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8375357a-1c23-48c0-ac0a-152126885644", false, null, null, "AQAAAAIAAYagAAAAEOn4nSAXIivPyFwcwdEy1TkIcmVIViX0/2hwXlgcHQAKankpwuMfAgebFMDZUPrqOQ==", "c72162dd-314d-48e9-85c2-7b3d5346631e" });
        }
    }
}
