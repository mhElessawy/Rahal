using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RahalWeb.Migrations
{
    public partial class MoveMonthlyOtherObligationsToGeneralSettings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IncludeMonthlyOtherObligations",
                table: "DeffInformation",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "PaidOtherObligations",
                table: "Bill",
                type: "money",
                nullable: true);

            migrationBuilder.DropColumn(
                name: "IncludeMonthlyOtherObligations",
                table: "PasswordData");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IncludeMonthlyOtherObligations",
                table: "PasswordData",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.DropColumn(
                name: "PaidOtherObligations",
                table: "Bill");

            migrationBuilder.DropColumn(
                name: "IncludeMonthlyOtherObligations",
                table: "DeffInformation");
        }
    }
}
