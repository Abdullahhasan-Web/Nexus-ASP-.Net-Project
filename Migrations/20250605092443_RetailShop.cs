using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Migrations
{
    /// <inheritdoc />
    public partial class RetailShop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RetailShops_Citys_CityId",
                table: "RetailShops");

            migrationBuilder.DropForeignKey(
                name: "FK_User_RetailShops_RetailShopId",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_RetailShopId",
                table: "User");

            migrationBuilder.DropColumn(
                name: "RetailShopId",
                table: "User");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "RetailShops");

            migrationBuilder.RenameColumn(
                name: "CityId",
                table: "RetailShops",
                newName: "CityCode");

            migrationBuilder.RenameIndex(
                name: "IX_RetailShops_CityId",
                table: "RetailShops",
                newName: "IX_RetailShops_CityCode");

            migrationBuilder.AlterColumn<string>(
                name: "ShopName",
                table: "RetailShops",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "RetailShops",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactNumber",
                table: "RetailShops",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "RetailShops",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RetailShops_Citys_CityCode",
                table: "RetailShops",
                column: "CityCode",
                principalTable: "Citys",
                principalColumn: "CityId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RetailShops_Citys_CityCode",
                table: "RetailShops");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "RetailShops");

            migrationBuilder.DropColumn(
                name: "ContactNumber",
                table: "RetailShops");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "RetailShops");

            migrationBuilder.RenameColumn(
                name: "CityCode",
                table: "RetailShops",
                newName: "CityId");

            migrationBuilder.RenameIndex(
                name: "IX_RetailShops_CityCode",
                table: "RetailShops",
                newName: "IX_RetailShops_CityId");

            migrationBuilder.AddColumn<int>(
                name: "RetailShopId",
                table: "User",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ShopName",
                table: "RetailShops",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "RetailShops",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_User_RetailShopId",
                table: "User",
                column: "RetailShopId");

            migrationBuilder.AddForeignKey(
                name: "FK_RetailShops_Citys_CityId",
                table: "RetailShops",
                column: "CityId",
                principalTable: "Citys",
                principalColumn: "CityId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_User_RetailShops_RetailShopId",
                table: "User",
                column: "RetailShopId",
                principalTable: "RetailShops",
                principalColumn: "RetailShopId");
        }
    }
}
