using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SimpleERP.Migrations;

public partial class AdicionarCadastrosCompartilhados : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Cliente",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Documento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                Telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                Endereco = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                Ativo = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cliente", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "Fornecedor",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                RazaoSocial = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                Documento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                Telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                Endereco = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                Ativo = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Fornecedor", x => x.id);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Cliente");
        migrationBuilder.DropTable(name: "Fornecedor");
    }
}
