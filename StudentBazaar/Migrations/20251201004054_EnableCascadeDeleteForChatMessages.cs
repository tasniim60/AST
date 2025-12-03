using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentBazaar.Web.Migrations
{
    /// <inheritdoc />
    public partial class EnableCascadeDeleteForChatMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChatMessages_Products_ProductId",
                table: "ChatMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartItems_Listings_ListingId",
                table: "ShoppingCartItems");

            migrationBuilder.AddForeignKey(
                name: "FK_ChatMessages_Products_ProductId",
                table: "ChatMessages",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartItems_Listings_ListingId",
                table: "ShoppingCartItems",
                column: "ListingId",
                principalTable: "Listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChatMessages_Products_ProductId",
                table: "ChatMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartItems_Listings_ListingId",
                table: "ShoppingCartItems");

            migrationBuilder.AddForeignKey(
                name: "FK_ChatMessages_Products_ProductId",
                table: "ChatMessages",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ShoppingCartItems_Listings_ListingId",
                table: "ShoppingCartItems",
                column: "ListingId",
                principalTable: "Listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
