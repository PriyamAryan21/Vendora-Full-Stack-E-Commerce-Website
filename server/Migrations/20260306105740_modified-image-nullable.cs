using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace server.Migrations
{
    /// <inheritdoc />
    public partial class modifiedimagenullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "InStock",
                table: "products");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "categories");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "brands");

            migrationBuilder.AlterColumn<int>(
                name: "ThumbnailId",
                table: "products",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ImageId",
                table: "categories",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ImageId",
                table: "brands",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_products_ThumbnailId",
                table: "products",
                column: "ThumbnailId",
                unique: true,
                filter: "[ThumbnailId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_categories_ImageId",
                table: "categories",
                column: "ImageId",
                unique: true,
                filter: "[ImageId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_brands_ImageId",
                table: "brands",
                column: "ImageId",
                unique: true,
                filter: "[ImageId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_brands_images_ImageId",
                table: "brands",
                column: "ImageId",
                principalTable: "images",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_categories_images_ImageId",
                table: "categories",
                column: "ImageId",
                principalTable: "images",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_products_images_ThumbnailId",
                table: "products",
                column: "ThumbnailId",
                principalTable: "images",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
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

            migrationBuilder.AlterColumn<int>(
                name: "ThumbnailId",
                table: "products",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "InStock",
                table: "products",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "ImageId",
                table: "categories",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "categories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "ImageId",
                table: "brands",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "brands",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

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
    }
}
