using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RhProject1.Data.Migrations
{
    /// <inheritdoc />
    public partial class taboffreemploi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OffresEmploi",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Titre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Lieu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TypeContrat = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DatePublication = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Salaire = table.Column<int>(type: "int", nullable: true),
                    NiveauEtude = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Experience = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Secteur = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EstActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OffresEmploi", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OffresEmploi");
        }
    }
}
