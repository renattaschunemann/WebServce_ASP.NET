using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcoTrack.Esg.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateOracleEsgSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TB_TIPO_RESIDUO",
                columns: table => new
                {
                    id_tipo_residuo = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 7 INCREMENT BY 1"),
                    nome = table.Column<string>(type: "NVARCHAR2(60)", maxLength: 60, nullable: false),
                    reciclavel = table.Column<string>(type: "NVARCHAR2(1)", maxLength: 1, nullable: false),
                    destinacao_correta = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_TIPO_RESIDUO", x => x.id_tipo_residuo);
                });

            migrationBuilder.CreateTable(
                name: "TB_USUARIO",
                columns: table => new
                {
                    id_usuario = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 5 INCREMENT BY 1"),
                    login = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    senha = table.Column<string>(type: "NVARCHAR2(255)", maxLength: 255, nullable: false),
                    role = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_USUARIO", x => x.id_usuario);
                });

            migrationBuilder.CreateTable(
                name: "TB_PONTO_COLETA",
                columns: table => new
                {
                    id_ponto = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 5 INCREMENT BY 1"),
                    id_tipo_residuo = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    nome = table.Column<string>(type: "NVARCHAR2(80)", maxLength: 80, nullable: false),
                    localizacao = table.Column<string>(type: "NVARCHAR2(150)", maxLength: 150, nullable: false),
                    capacidade_kg = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    limite_alerta_kg = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    volume_atual_kg = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    status = table.Column<string>(type: "NVARCHAR2(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_PONTO_COLETA", x => x.id_ponto);
                    table.ForeignKey(
                        name: "FK_TB_PONTO_COLETA_TB_TIPO_RESIDUO_id_tipo_residuo",
                        column: x => x.id_tipo_residuo,
                        principalTable: "TB_TIPO_RESIDUO",
                        principalColumn: "id_tipo_residuo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TB_COLETA",
                columns: table => new
                {
                    id_coleta = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 5 INCREMENT BY 1"),
                    id_ponto = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    data_solicitacao = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    data_coleta = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true),
                    quantidade_coletada_kg = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    status = table.Column<string>(type: "NVARCHAR2(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_COLETA", x => x.id_coleta);
                    table.ForeignKey(
                        name: "FK_TB_COLETA_TB_PONTO_COLETA_id_ponto",
                        column: x => x.id_ponto,
                        principalTable: "TB_PONTO_COLETA",
                        principalColumn: "id_ponto",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TB_DESCARTE",
                columns: table => new
                {
                    id_descarte = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 5 INCREMENT BY 1"),
                    id_ponto = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_tipo_residuo = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    quantidade_kg = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    data_descarte = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    descarte_correto = table.Column<string>(type: "NVARCHAR2(1)", maxLength: 1, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_DESCARTE", x => x.id_descarte);
                    table.ForeignKey(
                        name: "FK_TB_DESCARTE_TB_PONTO_COLETA_id_ponto",
                        column: x => x.id_ponto,
                        principalTable: "TB_PONTO_COLETA",
                        principalColumn: "id_ponto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TB_DESCARTE_TB_TIPO_RESIDUO_id_tipo_residuo",
                        column: x => x.id_tipo_residuo,
                        principalTable: "TB_TIPO_RESIDUO",
                        principalColumn: "id_tipo_residuo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TB_NOTIFICACAO",
                columns: table => new
                {
                    id_notificacao = table.Column<long>(type: "NUMBER(19)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 5 INCREMENT BY 1"),
                    id_ponto = table.Column<long>(type: "NUMBER(19)", nullable: false),
                    id_descarte = table.Column<long>(type: "NUMBER(19)", nullable: true),
                    tipo_notificacao = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: false),
                    mensagem = table.Column<string>(type: "NVARCHAR2(400)", maxLength: 400, nullable: false),
                    data_criacao = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    status_envio = table.Column<string>(type: "NVARCHAR2(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_NOTIFICACAO", x => x.id_notificacao);
                    table.ForeignKey(
                        name: "FK_TB_NOTIFICACAO_TB_DESCARTE_id_descarte",
                        column: x => x.id_descarte,
                        principalTable: "TB_DESCARTE",
                        principalColumn: "id_descarte");
                    table.ForeignKey(
                        name: "FK_TB_NOTIFICACAO_TB_PONTO_COLETA_id_ponto",
                        column: x => x.id_ponto,
                        principalTable: "TB_PONTO_COLETA",
                        principalColumn: "id_ponto",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "TB_TIPO_RESIDUO",
                columns: new[] { "id_tipo_residuo", "destinacao_correta", "nome", "reciclavel" },
                values: new object[,]
                {
                    { 1L, "Encaminhar para triagem de polímeros (PEAD, PET, PP) e reciclagem mecânica.", "Plástico", "S" },
                    { 2L, "Armazenar seco e limpo para desfibramento e fabricação de novas embalagens.", "Papel e Papelão", "S" },
                    { 3L, "Separar por coloração para moagem e fundição em novos frascos e garrafas 100% recicláveis.", "Vidro", "S" },
                    { 4L, "Prensagem e encaminhamento para fundição secundária com 95% de economia energética.", "Metal e Alumínio", "S" },
                    { 5L, "Destinar à compostagem termofílica ou biodigestão anaeróbica para produção de adubo e biogás.", "Resíduo Orgânico", "N" },
                    { 6L, "Desmontagem técnica para remoção de metais pesados e recuperação de metais nobres (ouro, cobre, prata).", "Lixo Eletrônico", "S" }
                });

            migrationBuilder.InsertData(
                table: "TB_USUARIO",
                columns: new[] { "id_usuario", "login", "role", "senha" },
                values: new object[,]
                {
                    { 1L, "admin@ecotrack.com", "ADMIN", "12345678" },
                    { 2L, "operador@ecotrack.com", "OPERADOR", "12345678" },
                    { 3L, "gestor@ecotrack.com", "OPERADOR", "12345678" },
                    { 4L, "cidadao@ecotrack.com", "CIDADAO", "12345678" }
                });

            migrationBuilder.InsertData(
                table: "TB_PONTO_COLETA",
                columns: new[] { "id_ponto", "capacidade_kg", "id_tipo_residuo", "limite_alerta_kg", "localizacao", "nome", "status", "volume_atual_kg" },
                values: new object[,]
                {
                    { 1L, 500.00m, 1L, 400.00m, "Av. Paulista, 1000 - Bela Vista, São Paulo", "Ecoponto Central - Plásticos", "ATIVO", 150.00m },
                    { 2L, 400.00m, 2L, 320.00m, "Av. Paulista, 1000 - Bela Vista, São Paulo", "Ecoponto Central - Papel e Papelão", "ATIVO", 80.00m },
                    { 3L, 600.00m, 3L, 480.00m, "Av. Pedro Álvares Cabral, s/n - Portão 3", "Ecoponto Parque Ibirapuera - Vidros", "CHEIO", 480.00m },
                    { 4L, 250.00m, 6L, 200.00m, "Av. Lins de Vasconcelos, 1222 - Aclimação", "Ecoponto Campus FIAP - Eletrônicos", "ATIVO", 35.00m }
                });

            migrationBuilder.InsertData(
                table: "TB_COLETA",
                columns: new[] { "id_coleta", "data_coleta", "data_solicitacao", "id_ponto", "quantidade_coletada_kg", "status" },
                values: new object[,]
                {
                    { 1L, null, new DateTime(2026, 11, 19, 12, 0, 0, 0, DateTimeKind.Utc), 3L, null, "SOLICITADA" },
                    { 2L, new DateTime(2026, 11, 11, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 10, 12, 0, 0, 0, DateTimeKind.Utc), 1L, 380.00m, "REALIZADA" },
                    { 3L, new DateTime(2026, 11, 13, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 12, 12, 0, 0, 0, DateTimeKind.Utc), 2L, 290.00m, "REALIZADA" },
                    { 4L, null, new DateTime(2026, 11, 5, 12, 0, 0, 0, DateTimeKind.Utc), 4L, null, "CANCELADA" }
                });

            migrationBuilder.InsertData(
                table: "TB_DESCARTE",
                columns: new[] { "id_descarte", "data_descarte", "descarte_correto", "id_ponto", "id_tipo_residuo", "quantidade_kg" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 11, 17, 12, 0, 0, 0, DateTimeKind.Utc), "S", 1L, 1L, 15.50m },
                    { 2L, new DateTime(2026, 11, 18, 12, 0, 0, 0, DateTimeKind.Utc), "S", 2L, 2L, 8.20m },
                    { 3L, new DateTime(2026, 11, 19, 12, 0, 0, 0, DateTimeKind.Utc), "N", 3L, 1L, 3.00m },
                    { 4L, new DateTime(2026, 11, 20, 12, 0, 0, 0, DateTimeKind.Utc), "S", 4L, 6L, 12.00m }
                });

            migrationBuilder.InsertData(
                table: "TB_NOTIFICACAO",
                columns: new[] { "id_notificacao", "data_criacao", "id_descarte", "id_ponto", "mensagem", "status_envio", "tipo_notificacao" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 11, 19, 12, 0, 0, 0, DateTimeKind.Utc), null, 3L, "Alerta automático: O ponto Ecoponto Parque Ibirapuera - Vidros atingiu o limite de 480.00 kg. Coleta solicitada.", "PENDENTE", "LIMITE_ATINGIDO" },
                    { 3L, new DateTime(2026, 11, 11, 12, 0, 0, 0, DateTimeKind.Utc), null, 1L, "A coleta do Ecoponto Central - Plásticos foi concluída com sucesso. 380.00 kg recolhidos.", "ENVIADO", "COLETA_CONCLUIDA" },
                    { 4L, new DateTime(2026, 11, 20, 12, 0, 0, 0, DateTimeKind.Utc), null, 4L, "Ecoponto Campus FIAP - Eletrônicos em monitoramento preventivo de capacidade.", "PENDENTE", "ALERTA_CAPACIDADE" },
                    { 2L, new DateTime(2026, 11, 19, 12, 0, 0, 0, DateTimeKind.Utc), 3L, 3L, "Atenção: Registro de descarte incorreto no Ecoponto Parque Ibirapuera - Vidros. Material depositado não condiz com o tipo do ponto.", "ENVIADO", "DESCARTE_INCORRETO" }
                });

            migrationBuilder.CreateIndex(
                name: "IDX_TB_COLETA_PONTO",
                table: "TB_COLETA",
                column: "id_ponto");

            migrationBuilder.CreateIndex(
                name: "IDX_TB_COLETA_STATUS",
                table: "TB_COLETA",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IDX_TB_DESCARTE_CORRETO",
                table: "TB_DESCARTE",
                column: "descarte_correto");

            migrationBuilder.CreateIndex(
                name: "IDX_TB_DESCARTE_DATA",
                table: "TB_DESCARTE",
                column: "data_descarte");

            migrationBuilder.CreateIndex(
                name: "IDX_TB_DESCARTE_PONTO",
                table: "TB_DESCARTE",
                column: "id_ponto");

            migrationBuilder.CreateIndex(
                name: "IX_TB_DESCARTE_id_tipo_residuo",
                table: "TB_DESCARTE",
                column: "id_tipo_residuo");

            migrationBuilder.CreateIndex(
                name: "IDX_TB_NOTIFICACAO_PONTO",
                table: "TB_NOTIFICACAO",
                column: "id_ponto");

            migrationBuilder.CreateIndex(
                name: "IDX_TB_NOTIFICACAO_STATUS",
                table: "TB_NOTIFICACAO",
                column: "status_envio");

            migrationBuilder.CreateIndex(
                name: "IX_TB_NOTIFICACAO_id_descarte",
                table: "TB_NOTIFICACAO",
                column: "id_descarte");

            migrationBuilder.CreateIndex(
                name: "IDX_TB_PONTO_COLETA_STATUS",
                table: "TB_PONTO_COLETA",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IDX_TB_PONTO_COLETA_TIPO",
                table: "TB_PONTO_COLETA",
                column: "id_tipo_residuo");

            migrationBuilder.CreateIndex(
                name: "IDX_TB_TIPO_RESIDUO_NOME",
                table: "TB_TIPO_RESIDUO",
                column: "nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IDX_TB_USUARIO_LOGIN",
                table: "TB_USUARIO",
                column: "login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_COLETA");

            migrationBuilder.DropTable(
                name: "TB_NOTIFICACAO");

            migrationBuilder.DropTable(
                name: "TB_USUARIO");

            migrationBuilder.DropTable(
                name: "TB_DESCARTE");

            migrationBuilder.DropTable(
                name: "TB_PONTO_COLETA");

            migrationBuilder.DropTable(
                name: "TB_TIPO_RESIDUO");
        }
    }
}
