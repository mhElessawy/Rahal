using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace RahalWeb.Migrations
{
    public partial class AddReportPermissions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(name: "ReportsView", table: "PasswordData", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "ReportCollection", table: "PasswordData", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "ReportDebitCollection", table: "PasswordData", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "ReportDebitAddition", table: "PasswordData", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "ReportExpenses", table: "PasswordData", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "ReportCollectionAudit", table: "PasswordData", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "ReportStoppedEmployees", table: "PasswordData", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "ReportEmployeeCustody", table: "PasswordData", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "ReportCompanyDebitsSummary", table: "PasswordData", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<bool>(name: "ReportCompanyDebitsDetails", table: "PasswordData", type: "bit", nullable: false, defaultValue: false);
        }
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "ReportsView", table: "PasswordData");
            migrationBuilder.DropColumn(name: "ReportCollection", table: "PasswordData");
            migrationBuilder.DropColumn(name: "ReportDebitCollection", table: "PasswordData");
            migrationBuilder.DropColumn(name: "ReportDebitAddition", table: "PasswordData");
            migrationBuilder.DropColumn(name: "ReportExpenses", table: "PasswordData");
            migrationBuilder.DropColumn(name: "ReportCollectionAudit", table: "PasswordData");
            migrationBuilder.DropColumn(name: "ReportStoppedEmployees", table: "PasswordData");
            migrationBuilder.DropColumn(name: "ReportEmployeeCustody", table: "PasswordData");
            migrationBuilder.DropColumn(name: "ReportCompanyDebitsSummary", table: "PasswordData");
            migrationBuilder.DropColumn(name: "ReportCompanyDebitsDetails", table: "PasswordData");
        }
    }
}
