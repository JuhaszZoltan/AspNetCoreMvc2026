using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkshopWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkshopInstructor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InstructorId",
                table: "Workshops",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Workshops_InstructorId",
                table: "Workshops",
                column: "InstructorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Workshops_AspNetUsers_InstructorId",
                table: "Workshops",
                column: "InstructorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workshops_AspNetUsers_InstructorId",
                table: "Workshops");

            migrationBuilder.DropIndex(
                name: "IX_Workshops_InstructorId",
                table: "Workshops");

            migrationBuilder.DropColumn(
                name: "InstructorId",
                table: "Workshops");
        }
    }
}
