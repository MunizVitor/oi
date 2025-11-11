using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace teste_revisao.Migrations
{
    /// <inheritdoc />
    public partial class MigrationtesteRevisao_1_0_0_0 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CLIENTE",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "char(36)", nullable: false),
                    NM_CLIENTE = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    NR_CPF = table.Column<string>(type: "varchar(11)", maxLength: 11, nullable: false),
                    IN_ATIVO = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLIENTE", x => x.ID);
                })
                .Annotation("MySQL:Charset", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CLIENTE");
        }
    }
}
