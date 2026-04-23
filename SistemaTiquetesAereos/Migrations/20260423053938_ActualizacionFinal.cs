using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaTiquetesAereos.Migrations
{
    /// <inheritdoc />
    public partial class ActualizacionFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_Reservas_ReservaId",
                table: "Pagos");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Clientes_ClienteId",
                table: "Reservas");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservas_Vuelos_VueloId",
                table: "Reservas");

            migrationBuilder.DropForeignKey(
                name: "FK_Tiquetes_Reservas_ReservaId",
                table: "Tiquetes");

            migrationBuilder.DropIndex(
                name: "IX_Tiquetes_ReservaId",
                table: "Tiquetes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reservas",
                table: "Reservas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Pagos",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "CodigoUnico",
                table: "Tiquetes");

            migrationBuilder.RenameTable(
                name: "Reservas",
                newName: "Reserva");

            migrationBuilder.RenameTable(
                name: "Pagos",
                newName: "Pago");

            migrationBuilder.RenameColumn(
                name: "ReservaId",
                table: "Tiquetes",
                newName: "VueloId");

            migrationBuilder.RenameColumn(
                name: "FechaEmision",
                table: "Tiquetes",
                newName: "FechaCompra");

            migrationBuilder.RenameIndex(
                name: "IX_Reservas_VueloId",
                table: "Reserva",
                newName: "IX_Reserva_VueloId");

            migrationBuilder.RenameIndex(
                name: "IX_Reservas_ClienteId",
                table: "Reserva",
                newName: "IX_Reserva_ClienteId");

            migrationBuilder.RenameIndex(
                name: "IX_Pagos_ReservaId",
                table: "Pago",
                newName: "IX_Pago_ReservaId");

            migrationBuilder.AddColumn<int>(
                name: "ClienteId",
                table: "Tiquetes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TiqueteId",
                table: "Reserva",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reserva",
                table: "Reserva",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Pago",
                table: "Pago",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Tiquetes_ClienteId",
                table: "Tiquetes",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Tiquetes_VueloId",
                table: "Tiquetes",
                column: "VueloId");

            migrationBuilder.CreateIndex(
                name: "IX_Reserva_TiqueteId",
                table: "Reserva",
                column: "TiqueteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pago_Reserva_ReservaId",
                table: "Pago",
                column: "ReservaId",
                principalTable: "Reserva",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reserva_Clientes_ClienteId",
                table: "Reserva",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reserva_Tiquetes_TiqueteId",
                table: "Reserva",
                column: "TiqueteId",
                principalTable: "Tiquetes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reserva_Vuelos_VueloId",
                table: "Reserva",
                column: "VueloId",
                principalTable: "Vuelos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tiquetes_Clientes_ClienteId",
                table: "Tiquetes",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tiquetes_Vuelos_VueloId",
                table: "Tiquetes",
                column: "VueloId",
                principalTable: "Vuelos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pago_Reserva_ReservaId",
                table: "Pago");

            migrationBuilder.DropForeignKey(
                name: "FK_Reserva_Clientes_ClienteId",
                table: "Reserva");

            migrationBuilder.DropForeignKey(
                name: "FK_Reserva_Tiquetes_TiqueteId",
                table: "Reserva");

            migrationBuilder.DropForeignKey(
                name: "FK_Reserva_Vuelos_VueloId",
                table: "Reserva");

            migrationBuilder.DropForeignKey(
                name: "FK_Tiquetes_Clientes_ClienteId",
                table: "Tiquetes");

            migrationBuilder.DropForeignKey(
                name: "FK_Tiquetes_Vuelos_VueloId",
                table: "Tiquetes");

            migrationBuilder.DropIndex(
                name: "IX_Tiquetes_ClienteId",
                table: "Tiquetes");

            migrationBuilder.DropIndex(
                name: "IX_Tiquetes_VueloId",
                table: "Tiquetes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reserva",
                table: "Reserva");

            migrationBuilder.DropIndex(
                name: "IX_Reserva_TiqueteId",
                table: "Reserva");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Pago",
                table: "Pago");

            migrationBuilder.DropColumn(
                name: "ClienteId",
                table: "Tiquetes");

            migrationBuilder.DropColumn(
                name: "TiqueteId",
                table: "Reserva");

            migrationBuilder.RenameTable(
                name: "Reserva",
                newName: "Reservas");

            migrationBuilder.RenameTable(
                name: "Pago",
                newName: "Pagos");

            migrationBuilder.RenameColumn(
                name: "VueloId",
                table: "Tiquetes",
                newName: "ReservaId");

            migrationBuilder.RenameColumn(
                name: "FechaCompra",
                table: "Tiquetes",
                newName: "FechaEmision");

            migrationBuilder.RenameIndex(
                name: "IX_Reserva_VueloId",
                table: "Reservas",
                newName: "IX_Reservas_VueloId");

            migrationBuilder.RenameIndex(
                name: "IX_Reserva_ClienteId",
                table: "Reservas",
                newName: "IX_Reservas_ClienteId");

            migrationBuilder.RenameIndex(
                name: "IX_Pago_ReservaId",
                table: "Pagos",
                newName: "IX_Pagos_ReservaId");

            migrationBuilder.AddColumn<string>(
                name: "CodigoUnico",
                table: "Tiquetes",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reservas",
                table: "Reservas",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Pagos",
                table: "Pagos",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Tiquetes_ReservaId",
                table: "Tiquetes",
                column: "ReservaId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_Reservas_ReservaId",
                table: "Pagos",
                column: "ReservaId",
                principalTable: "Reservas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Clientes_ClienteId",
                table: "Reservas",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservas_Vuelos_VueloId",
                table: "Reservas",
                column: "VueloId",
                principalTable: "Vuelos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tiquetes_Reservas_ReservaId",
                table: "Tiquetes",
                column: "ReservaId",
                principalTable: "Reservas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
