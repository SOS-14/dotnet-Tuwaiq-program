using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace T.Migrations
{
    /// <inheritdoc />
    public partial class Doctor_fixName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Dcotor",
                table: "Dcotor");

            migrationBuilder.RenameTable(
                name: "Dcotor",
                newName: "Doctor");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Doctor",
                table: "Doctor",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Doctor",
                table: "Doctor");

            migrationBuilder.RenameTable(
                name: "Doctor",
                newName: "Dcotor");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Dcotor",
                table: "Dcotor",
                column: "Id");
        }
    }
}
