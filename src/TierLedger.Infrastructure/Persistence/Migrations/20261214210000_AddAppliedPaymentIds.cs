using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TierLedger.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAppliedPaymentIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppliedPaymentIds",
                table: "PaymentProcesses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppliedPaymentIds",
                table: "PaymentProcesses");
        }
    }
}
