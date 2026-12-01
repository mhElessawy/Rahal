using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RahalWeb.Migrations
{
    public partial class AddBillPaidLatePay : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Historical bills cannot be matched reliably to same-day employee fines.
            migrationBuilder.AddColumn<decimal>(
                name: "PaidLatePay",
                table: "Bill",
                type: "money",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "PaidLatePay", table: "Bill");
        }
    }
}
