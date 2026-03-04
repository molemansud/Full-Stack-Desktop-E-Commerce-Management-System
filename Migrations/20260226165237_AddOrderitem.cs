using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Perfume_shop.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderitem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItem_Orders_OrderId",
                table: "OrderItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderItem",
                table: "OrderItem");

            migrationBuilder.RenameTable(
                name: "OrderItem",
                newName: "Orderitems");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItem_OrderId",
                table: "Orderitems",
                newName: "IX_Orderitems_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Orderitems",
                table: "Orderitems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orderitems_Orders_OrderId",
                table: "Orderitems",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orderitems_Orders_OrderId",
                table: "Orderitems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Orderitems",
                table: "Orderitems");

            migrationBuilder.RenameTable(
                name: "Orderitems",
                newName: "OrderItem");

            migrationBuilder.RenameIndex(
                name: "IX_Orderitems_OrderId",
                table: "OrderItem",
                newName: "IX_OrderItem_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderItem",
                table: "OrderItem",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItem_Orders_OrderId",
                table: "OrderItem",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
