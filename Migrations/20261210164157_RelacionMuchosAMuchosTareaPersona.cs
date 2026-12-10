using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gestor_tarea.Migrations
{
    /// <inheritdoc />
    public partial class RelacionMuchosAMuchosTareaPersona : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "personas",
                columns: table => new
                {
                    uuid = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    correo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_personas", x => x.uuid);
                });

            migrationBuilder.CreateTable(
                name: "tareas",
                columns: table => new
                {
                    uuid = table.Column<Guid>(type: "uuid", nullable: false),
                    titulo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tareas", x => x.uuid);
                });

            migrationBuilder.CreateTable(
                name: "tarea_personas",
                columns: table => new
                {
                    tarea_uuid = table.Column<Guid>(type: "uuid", nullable: false),
                    persona_uuid = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tarea_personas", x => new { x.tarea_uuid, x.persona_uuid });
                    table.ForeignKey(
                        name: "FK_tarea_personas_personas_persona_uuid",
                        column: x => x.persona_uuid,
                        principalTable: "personas",
                        principalColumn: "uuid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tarea_personas_tareas_tarea_uuid",
                        column: x => x.tarea_uuid,
                        principalTable: "tareas",
                        principalColumn: "uuid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_personas_correo",
                table: "personas",
                column: "correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tarea_personas_persona_uuid",
                table: "tarea_personas",
                column: "persona_uuid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tarea_personas");

            migrationBuilder.DropTable(
                name: "personas");

            migrationBuilder.DropTable(
                name: "tareas");
        }
    }
}
