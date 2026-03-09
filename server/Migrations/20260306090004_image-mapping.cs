using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace server.Migrations
{
    /// <inheritdoc />
    public partial class imagemapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ThumbnailId",
                table: "products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ImageId",
                table: "categories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ImageId",
                table: "brands",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_products_ThumbnailId",
                table: "products",
                column: "ThumbnailId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_categories_ImageId",
                table: "categories",
                column: "ImageId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_brands_ImageId",
                table: "brands",
                column: "ImageId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_brands_images_ImageId",
                table: "brands",
                column: "ImageId",
                principalTable: "images",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_categories_images_ImageId",
                table: "categories",
                column: "ImageId",
                principalTable: "images",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_products_images_ThumbnailId",
                table: "products",
                column: "ThumbnailId",
                principalTable: "images",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_brands_images_ImageId",
                table: "brands");

            migrationBuilder.DropForeignKey(
                name: "FK_categories_images_ImageId",
                table: "categories");

            migrationBuilder.DropForeignKey(
                name: "FK_products_images_ThumbnailId",
                table: "products");

            migrationBuilder.DropIndex(
                name: "IX_products_ThumbnailId",
                table: "products");

            migrationBuilder.DropIndex(
                name: "IX_categories_ImageId",
                table: "categories");

            migrationBuilder.DropIndex(
                name: "IX_brands_ImageId",
                table: "brands");

            migrationBuilder.DropColumn(
                name: "ThumbnailId",
                table: "products");

            migrationBuilder.DropColumn(
                name: "ImageId",
                table: "categories");

            migrationBuilder.DropColumn(
                name: "ImageId",
                table: "brands");
        }
    }
}
