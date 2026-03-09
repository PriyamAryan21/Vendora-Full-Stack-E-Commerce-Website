using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace server.Migrations
{
    /// <inheritdoc />
    public partial class imageentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_productsReviews_products_ProductId1",
                table: "productsReviews");

            migrationBuilder.DropIndex(
                name: "IX_productsReviews_ProductId1",
                table: "productsReviews");

            migrationBuilder.DropColumn(
                name: "ProductId1",
                table: "productsReviews");

            migrationBuilder.AlterColumn<int>(
                name: "ProductId",
                table: "productsReviews",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "images",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageNameExt = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_images", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_productsReviews_ProductId",
                table: "productsReviews",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_productsReviews_products_ProductId",
                table: "productsReviews",
                column: "ProductId",
                principalTable: "products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_productsReviews_products_ProductId",
                table: "productsReviews");

            migrationBuilder.DropTable(
                name: "images");

            migrationBuilder.DropIndex(
                name: "IX_productsReviews_ProductId",
                table: "productsReviews");

            migrationBuilder.AlterColumn<string>(
                name: "ProductId",
                table: "productsReviews",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ProductId1",
                table: "productsReviews",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_productsReviews_ProductId1",
                table: "productsReviews",
                column: "ProductId1");

            migrationBuilder.AddForeignKey(
                name: "FK_productsReviews_products_ProductId1",
                table: "productsReviews",
                column: "ProductId1",
                principalTable: "products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
