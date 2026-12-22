using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpensasPro.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjustesEntidades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistorialCambiosGestiones");

            migrationBuilder.DropTable(
                name: "Gestiones");

            migrationBuilder.AlterColumn<int>(
                name: "Codigo",
                table: "Contratos",
                type: "int",
                maxLength: 4,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(4)",
                oldMaxLength: 4);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Codigo",
                table: "Contratos",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 4);

            migrationBuilder.CreateTable(
                name: "Gestiones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContratoId = table.Column<int>(type: "int", nullable: false),
                    UsuarioReponsableId = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaProgramada = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TipoAsunto = table.Column<int>(type: "int", nullable: false),
                    TipoGestion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gestiones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gestiones_Contratos_ContratoId",
                        column: x => x.ContratoId,
                        principalTable: "Contratos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Gestiones_Usuarios_UsuarioReponsableId",
                        column: x => x.UsuarioReponsableId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistorialCambiosGestiones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GestionId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Comentario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialCambiosGestiones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialCambiosGestiones_Gestiones_GestionId",
                        column: x => x.GestionId,
                        principalTable: "Gestiones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HistorialCambiosGestiones_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gestiones_ContratoId",
                table: "Gestiones",
                column: "ContratoId");

            migrationBuilder.CreateIndex(
                name: "IX_Gestiones_UsuarioReponsableId",
                table: "Gestiones",
                column: "UsuarioReponsableId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialCambiosGestiones_GestionId",
                table: "HistorialCambiosGestiones",
                column: "GestionId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialCambiosGestiones_UsuarioId",
                table: "HistorialCambiosGestiones",
                column: "UsuarioId");
        }
    }
}
