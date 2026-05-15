using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OAIP_11LAB_Karimova.Migrations
{
    /// <inheritdoc />
    public partial class ChangeClientDeleteBehaviorToCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Deals_Managers_ManagerId",
                table: "Deals");

            migrationBuilder.AddForeignKey(
                name: "FK_Deals_Managers_ManagerId",
                table: "Deals",
                column: "ManagerId",
                principalTable: "Managers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Deals_Managers_ManagerId",
                table: "Deals");

            migrationBuilder.AddForeignKey(
                name: "FK_Deals_Managers_ManagerId",
                table: "Deals",
                column: "ManagerId",
                principalTable: "Managers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
