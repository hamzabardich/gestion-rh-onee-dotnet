using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhProject1.Data.Migrations
{
    /// <inheritdoc />
    public partial class demmandes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Demmandes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DemmandeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    offreEmploiId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    prenom = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CIN = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateSoumission = table.Column<DateTime>(type: "datetime2", nullable: false),
                    age = table.Column<int>(type: "int", nullable: true),
                    NiveauEtude = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Experience = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CarteNational = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CV = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Demmandes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Demmandes_OffresEmploi_offreEmploiId",
                        column: x => x.offreEmploiId,
                        principalTable: "OffresEmploi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Demmandes_offreEmploiId",
                table: "Demmandes",
                column: "offreEmploiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Demmandes");
        }
    }
}
