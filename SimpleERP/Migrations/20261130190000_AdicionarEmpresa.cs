using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SimpleERP.Migrations;

public partial class AdicionarEmpresa : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Empresa",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Documento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                Moeda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                FusoHorario = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Idioma = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Empresa", x => x.id);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Empresa");
    }
}
