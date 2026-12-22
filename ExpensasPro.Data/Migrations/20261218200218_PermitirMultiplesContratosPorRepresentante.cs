using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpensasPro.Data.Migrations
{
    /// <inheritdoc />
    public partial class PermitirMultiplesContratosPorRepresentante : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Contratos_UsuarioRepresentanteId",
                table: "Contratos");

            migrationBuilder.CreateIndex(
                name: "IX_Contratos_UsuarioRepresentanteId",
                table: "Contratos",
                column: "UsuarioRepresentanteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Contratos_UsuarioRepresentanteId",
                table: "Contratos");

            migrationBuilder.CreateIndex(
                name: "IX_Contratos_UsuarioRepresentanteId",
                table: "Contratos",
                column: "UsuarioRepresentanteId",
                unique: true);
        }
    }
}
