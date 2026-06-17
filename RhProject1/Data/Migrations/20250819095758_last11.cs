using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhProject1.Data.Migrations
{
    /// <inheritdoc />
    public partial class last11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Demmandes_OffresEmploi_Id",
                table: "Demmandes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Demmandes",
                table: "Demmandes");

            migrationBuilder.DropColumn(
                name: "Id",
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

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "Demmandes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_Demmandes",
                table: "Demmandes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Demmandes_OffresEmploi_Id",
                table: "Demmandes",
                column: "Id",
                principalTable: "OffresEmploi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
