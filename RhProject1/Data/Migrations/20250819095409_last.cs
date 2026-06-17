using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhProject1.Data.Migrations
{
    /// <inheritdoc />
    public partial class last : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Demmandes_OffresEmploi_offreEmploiId",
                table: "Demmandes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Demmandes",
                table: "Demmandes");

            migrationBuilder.DropIndex(
                name: "IX_Demmandes_offreEmploiId",
                table: "Demmandes");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Demmandes");

            migrationBuilder.DropColumn(
                name: "offreEmploiId",
                table: "Demmandes");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Demmandes",
                table: "Demmandes",
                column: "DemmandeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Demmandes",
                table: "Demmandes");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Demmandes",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<Guid>(
                name: "offreEmploiId",
                table: "Demmandes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_Demmandes",
                table: "Demmandes",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Demmandes_offreEmploiId",
                table: "Demmandes",
                column: "offreEmploiId");

            migrationBuilder.AddForeignKey(
                name: "FK_Demmandes_OffresEmploi_offreEmploiId",
                table: "Demmandes",
                column: "offreEmploiId",
                principalTable: "OffresEmploi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
