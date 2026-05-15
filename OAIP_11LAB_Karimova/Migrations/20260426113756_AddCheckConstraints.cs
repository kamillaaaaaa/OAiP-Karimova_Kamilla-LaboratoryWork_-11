using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OAIP_11LAB_Karimova.Migrations
{
    /// <inheritdoc />
    public partial class AddCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Manager_BirthDate",
                table: "Managers",
                sql: "BirthDate <= GETDATE() AND BirthDate >= '1900-01-01'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Deal_Amount",
                table: "Deals",
                sql: "Amount > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Deal_Date",
                table: "Deals",
                sql: "Date <= GETDATE()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Manager_BirthDate",
                table: "Managers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Deal_Amount",
                table: "Deals");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Deal_Date",
                table: "Deals");
        }
    }
}
