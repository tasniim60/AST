using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentBazaar.Web.Migrations
{
    /// <inheritdoc />
    public partial class CascadeDeleteShoppingCartItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the existing foreign key constraint with RESTRICT/NO ACTION
            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartItems_Listings_ListingId",
                table: "ShoppingCartItems");

            // Recreate the foreign key with CASCADE delete
            // This ensures that when a Listing is deleted, all related ShoppingCartItems are automatically deleted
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
            // Drop the cascade foreign key
            migrationBuilder.DropForeignKey(
                name: "FK_ShoppingCartItems_Listings_ListingId",
                table: "ShoppingCartItems");

            // Restore the original RESTRICT foreign key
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

