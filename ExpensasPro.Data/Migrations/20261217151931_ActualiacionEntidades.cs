using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpensasPro.Data.Migrations
{
    /// <inheritdoc />
    public partial class ActualiacionEntidades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "CodigoConsorcio",
                table: "HistorialCambiosPedidos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Codigo",
                table: "Contratos",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Codigo",
                table: "Contratos");

            migrationBuilder.AlterColumn<int>(
                name: "CodigoConsorcio",
                table: "HistorialCambiosPedidos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
