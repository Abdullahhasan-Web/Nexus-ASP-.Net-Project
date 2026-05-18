using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Migrations
{
    /// <inheritdoc />
    public partial class Feedback : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_feedbacks_Customers_CustomerId",
                table: "feedbacks");

            migrationBuilder.DropColumn(
                name: "IsResolved",
                table: "feedbacks");

            migrationBuilder.RenameColumn(
                name: "SubmittedOn",
                table: "feedbacks",
                newName: "SubmittedAt");

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                table: "feedbacks",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "CustomerId",
                table: "feedbacks",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "feedbacks",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "feedbacks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "feedbacks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_feedbacks_Customers_CustomerId",
                table: "feedbacks",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_feedbacks_Customers_CustomerId",
                table: "feedbacks");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "feedbacks");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "feedbacks");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "feedbacks");

            migrationBuilder.RenameColumn(
                name: "SubmittedAt",
                table: "feedbacks",
                newName: "SubmittedOn");

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                table: "feedbacks",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<int>(
                name: "CustomerId",
                table: "feedbacks",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsResolved",
                table: "feedbacks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_feedbacks_Customers_CustomerId",
                table: "feedbacks",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
