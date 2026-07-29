using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VillagersRequired.Migrations
{
    /// <inheritdoc />
    public partial class FixAdminRoleNormalizedName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c3aaeb97-d2ba-4a53-a521-4eea61e59b35",
                column: "NormalizedName",
                value: "ADMIN");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOaBvrkj61Hledzag1elqKI5sudaXi6B1EH+uJEwAxaibq7lG1QBSr7nyjC6MVC1VA==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c3aaeb97-d2ba-4a53-a521-4eea61e59b35",
                column: "NormalizedName",
                value: "admin");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGnNGfDZ0nJIwdl2FPyK2gSKh+9SdirW4/9uQFv/TBrn/3Q+q9XLdt1WbvN/tmt3Sg==");
        }
    }
}
