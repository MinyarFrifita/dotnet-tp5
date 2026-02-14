using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonAppIdentity.Migrations
{
    /// <inheritdoc />
    public partial class FixPanierDbSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PanierParUsers_AspNetUsers_ApplicationUserId",
                table: "PanierParUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_PanierParUsers_Produits_ProduitId",
                table: "PanierParUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PanierParUsers",
                table: "PanierParUsers");

            migrationBuilder.DropIndex(
                name: "IX_PanierParUsers_ApplicationUserId",
                table: "PanierParUsers");

            migrationBuilder.RenameTable(
                name: "PanierParUsers",
                newName: "Paniers");

            migrationBuilder.RenameIndex(
                name: "IX_PanierParUsers_ProduitId",
                table: "Paniers",
                newName: "IX_Paniers_ProduitId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Paniers",
                table: "Paniers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Paniers_Produits_ProduitId",
                table: "Paniers",
                column: "ProduitId",
                principalTable: "Produits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Paniers_Produits_ProduitId",
                table: "Paniers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Paniers",
                table: "Paniers");

            migrationBuilder.RenameTable(
                name: "Paniers",
                newName: "PanierParUsers");

            migrationBuilder.RenameIndex(
                name: "IX_Paniers_ProduitId",
                table: "PanierParUsers",
                newName: "IX_PanierParUsers_ProduitId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PanierParUsers",
                table: "PanierParUsers",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_PanierParUsers_ApplicationUserId",
                table: "PanierParUsers",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_PanierParUsers_AspNetUsers_ApplicationUserId",
                table: "PanierParUsers",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PanierParUsers_Produits_ProduitId",
                table: "PanierParUsers",
                column: "ProduitId",
                principalTable: "Produits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
