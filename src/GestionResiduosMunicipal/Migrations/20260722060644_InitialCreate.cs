using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionResiduosMunicipal.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "rutas",
                columns: table => new
                {
                    id_ruta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_ruta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    zona = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    distancia_km = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    tiempo_estimado = table.Column<int>(type: "int", nullable: true),
                    estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rutas", x => x.id_ruta);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id_usuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    password_hash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    rol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    telefono = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    fecha_registro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id_usuario);
                    table.CheckConstraint("CK_usuarios_rol", "rol IN ('ciudadano','conductor','admin')");
                });

            migrationBuilder.CreateTable(
                name: "administradores",
                columns: table => new
                {
                    id_admin = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_usuario = table.Column<int>(type: "int", nullable: false),
                    area = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    nivel_acceso = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_administradores", x => x.id_admin);
                    table.ForeignKey(
                        name: "FK_administradores_usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ciudadanos",
                columns: table => new
                {
                    id_ciudadano = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_usuario = table.Column<int>(type: "int", nullable: false),
                    domicilio_lat = table.Column<decimal>(type: "decimal(10,8)", nullable: true),
                    domicilio_lng = table.Column<decimal>(type: "decimal(11,8)", nullable: true),
                    direccion_texto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    verificado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ciudadanos", x => x.id_ciudadano);
                    table.ForeignKey(
                        name: "FK_ciudadanos_usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "conductores",
                columns: table => new
                {
                    id_conductor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_usuario = table.Column<int>(type: "int", nullable: false),
                    licencia = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    vehiculo_placa = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    disponibilidad = table.Column<bool>(type: "bit", nullable: false),
                    zona_asignada = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conductores", x => x.id_conductor);
                    table.ForeignKey(
                        name: "FK_conductores_usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "camiones",
                columns: table => new
                {
                    id_camion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    placa = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    modelo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    capacidad_kg = table.Column<int>(type: "int", nullable: false),
                    estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    id_conductor = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_camiones", x => x.id_camion);
                    table.ForeignKey(
                        name: "FK_camiones_conductores_id_conductor",
                        column: x => x.id_conductor,
                        principalTable: "conductores",
                        principalColumn: "id_conductor");
                });

            migrationBuilder.CreateTable(
                name: "alertas",
                columns: table => new
                {
                    id_alerta = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_usuario = table.Column<int>(type: "int", nullable: false),
                    id_camion = table.Column<int>(type: "int", nullable: false),
                    mensaje = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    distancia_metros = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    fecha_alerta = table.Column<DateTime>(type: "datetime2", nullable: false),
                    leida = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alertas", x => x.id_alerta);
                    table.ForeignKey(
                        name: "FK_alertas_camiones_id_camion",
                        column: x => x.id_camion,
                        principalTable: "camiones",
                        principalColumn: "id_camion",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_alertas_usuarios_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "usuarios",
                        principalColumn: "id_usuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "asignaciones_ruta",
                columns: table => new
                {
                    id_asignacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_camion = table.Column<int>(type: "int", nullable: false),
                    id_ruta = table.Column<int>(type: "int", nullable: false),
                    fecha_asignacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_asignaciones_ruta", x => x.id_asignacion);
                    table.ForeignKey(
                        name: "FK_asignaciones_ruta_camiones_id_camion",
                        column: x => x.id_camion,
                        principalTable: "camiones",
                        principalColumn: "id_camion",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_asignaciones_ruta_rutas_id_ruta",
                        column: x => x.id_ruta,
                        principalTable: "rutas",
                        principalColumn: "id_ruta",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ubicaciones_gps",
                columns: table => new
                {
                    id_gps = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_camion = table.Column<int>(type: "int", nullable: false),
                    latitud = table.Column<decimal>(type: "decimal(10,8)", precision: 10, scale: 8, nullable: true),
                    longitud = table.Column<decimal>(type: "decimal(11,8)", precision: 11, scale: 8, nullable: true),
                    fecha_hora = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ubicaciones_gps", x => x.id_gps);
                    table.ForeignKey(
                        name: "FK_ubicaciones_gps_camiones_id_camion",
                        column: x => x.id_camion,
                        principalTable: "camiones",
                        principalColumn: "id_camion",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_administradores_id_usuario",
                table: "administradores",
                column: "id_usuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_alertas_id_camion",
                table: "alertas",
                column: "id_camion");

            migrationBuilder.CreateIndex(
                name: "IX_alertas_id_usuario",
                table: "alertas",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_asignaciones_ruta_id_camion",
                table: "asignaciones_ruta",
                column: "id_camion");

            migrationBuilder.CreateIndex(
                name: "IX_asignaciones_ruta_id_ruta",
                table: "asignaciones_ruta",
                column: "id_ruta");

            migrationBuilder.CreateIndex(
                name: "IX_camiones_id_conductor",
                table: "camiones",
                column: "id_conductor");

            migrationBuilder.CreateIndex(
                name: "IX_ciudadanos_id_usuario",
                table: "ciudadanos",
                column: "id_usuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_conductores_id_usuario",
                table: "conductores",
                column: "id_usuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ubicaciones_gps_id_camion",
                table: "ubicaciones_gps",
                column: "id_camion");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_email",
                table: "usuarios",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "administradores");

            migrationBuilder.DropTable(
                name: "alertas");

            migrationBuilder.DropTable(
                name: "asignaciones_ruta");

            migrationBuilder.DropTable(
                name: "ciudadanos");

            migrationBuilder.DropTable(
                name: "ubicaciones_gps");

            migrationBuilder.DropTable(
                name: "rutas");

            migrationBuilder.DropTable(
                name: "camiones");

            migrationBuilder.DropTable(
                name: "conductores");

            migrationBuilder.DropTable(
                name: "usuarios");
        }
    }
}
