CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
    "ProductVersion" TEXT NOT NULL
);

BEGIN TRANSACTION;

CREATE TABLE "TB_TIPO_RESIDUO" (
    "id_tipo_residuo" INTEGER NOT NULL CONSTRAINT "PK_TB_TIPO_RESIDUO" PRIMARY KEY AUTOINCREMENT,
    "nome" TEXT NOT NULL,
    "reciclavel" TEXT NOT NULL,
    "destinacao_correta" TEXT NOT NULL
);

CREATE TABLE "TB_USUARIO" (
    "id_usuario" INTEGER NOT NULL CONSTRAINT "PK_TB_USUARIO" PRIMARY KEY AUTOINCREMENT,
    "login" TEXT NOT NULL,
    "senha" TEXT NOT NULL,
    "role" TEXT NOT NULL
);

CREATE TABLE "TB_PONTO_COLETA" (
    "id_ponto" INTEGER NOT NULL CONSTRAINT "PK_TB_PONTO_COLETA" PRIMARY KEY AUTOINCREMENT,
    "id_tipo_residuo" INTEGER NOT NULL,
    "nome" TEXT NOT NULL,
    "localizacao" TEXT NOT NULL,
    "capacidade_kg" decimal(10,2) NOT NULL,
    "limite_alerta_kg" decimal(10,2) NOT NULL,
    "volume_atual_kg" decimal(10,2) NOT NULL,
    "status" TEXT NOT NULL,
    CONSTRAINT "FK_TB_PONTO_COLETA_TB_TIPO_RESIDUO_id_tipo_residuo" FOREIGN KEY ("id_tipo_residuo") REFERENCES "TB_TIPO_RESIDUO" ("id_tipo_residuo") ON DELETE RESTRICT
);

CREATE TABLE "TB_COLETA" (
    "id_coleta" INTEGER NOT NULL CONSTRAINT "PK_TB_COLETA" PRIMARY KEY AUTOINCREMENT,
    "id_ponto" INTEGER NOT NULL,
    "data_solicitacao" TEXT NOT NULL,
    "data_coleta" TEXT NULL,
    "quantidade_coletada_kg" decimal(10,2) NULL,
    "status" TEXT NOT NULL,
    CONSTRAINT "FK_TB_COLETA_TB_PONTO_COLETA_id_ponto" FOREIGN KEY ("id_ponto") REFERENCES "TB_PONTO_COLETA" ("id_ponto") ON DELETE RESTRICT
);

CREATE TABLE "TB_DESCARTE" (
    "id_descarte" INTEGER NOT NULL CONSTRAINT "PK_TB_DESCARTE" PRIMARY KEY AUTOINCREMENT,
    "id_ponto" INTEGER NOT NULL,
    "id_tipo_residuo" INTEGER NOT NULL,
    "quantidade_kg" decimal(10,2) NOT NULL,
    "data_descarte" TEXT NOT NULL,
    "descarte_correto" TEXT NOT NULL,
    CONSTRAINT "FK_TB_DESCARTE_TB_PONTO_COLETA_id_ponto" FOREIGN KEY ("id_ponto") REFERENCES "TB_PONTO_COLETA" ("id_ponto") ON DELETE RESTRICT,
    CONSTRAINT "FK_TB_DESCARTE_TB_TIPO_RESIDUO_id_tipo_residuo" FOREIGN KEY ("id_tipo_residuo") REFERENCES "TB_TIPO_RESIDUO" ("id_tipo_residuo") ON DELETE RESTRICT
);

CREATE TABLE "TB_NOTIFICACAO" (
    "id_notificacao" INTEGER NOT NULL CONSTRAINT "PK_TB_NOTIFICACAO" PRIMARY KEY AUTOINCREMENT,
    "id_ponto" INTEGER NOT NULL,
    "id_descarte" INTEGER NULL,
    "tipo_notificacao" TEXT NOT NULL,
    "mensagem" TEXT NOT NULL,
    "data_criacao" TEXT NOT NULL,
    "status_envio" TEXT NOT NULL,
    CONSTRAINT "FK_TB_NOTIFICACAO_TB_DESCARTE_id_descarte" FOREIGN KEY ("id_descarte") REFERENCES "TB_DESCARTE" ("id_descarte"),
    CONSTRAINT "FK_TB_NOTIFICACAO_TB_PONTO_COLETA_id_ponto" FOREIGN KEY ("id_ponto") REFERENCES "TB_PONTO_COLETA" ("id_ponto") ON DELETE CASCADE
);

INSERT INTO "TB_TIPO_RESIDUO" ("id_tipo_residuo", "destinacao_correta", "nome", "reciclavel")
VALUES (1, 'Encaminhar para triagem de polímeros (PEAD, PET, PP) e reciclagem mecânica.', 'Plástico', 'S');
SELECT changes();

INSERT INTO "TB_TIPO_RESIDUO" ("id_tipo_residuo", "destinacao_correta", "nome", "reciclavel")
VALUES (2, 'Armazenar seco e limpo para desfibramento e fabricação de novas embalagens.', 'Papel e Papelão', 'S');
SELECT changes();

INSERT INTO "TB_TIPO_RESIDUO" ("id_tipo_residuo", "destinacao_correta", "nome", "reciclavel")
VALUES (3, 'Separar por coloração para moagem e fundição em novos frascos e garrafas 100% recicláveis.', 'Vidro', 'S');
SELECT changes();

INSERT INTO "TB_TIPO_RESIDUO" ("id_tipo_residuo", "destinacao_correta", "nome", "reciclavel")
VALUES (4, 'Prensagem e encaminhamento para fundição secundária com 95% de economia energética.', 'Metal e Alumínio', 'S');
SELECT changes();

INSERT INTO "TB_TIPO_RESIDUO" ("id_tipo_residuo", "destinacao_correta", "nome", "reciclavel")
VALUES (5, 'Destinar à compostagem termofílica ou biodigestão anaeróbica para produção de adubo e biogás.', 'Resíduo Orgânico', 'N');
SELECT changes();

INSERT INTO "TB_TIPO_RESIDUO" ("id_tipo_residuo", "destinacao_correta", "nome", "reciclavel")
VALUES (6, 'Desmontagem técnica para remoção de metais pesados e recuperação de metais nobres (ouro, cobre, prata).', 'Lixo Eletrônico', 'S');
SELECT changes();


INSERT INTO "TB_USUARIO" ("id_usuario", "login", "role", "senha")
VALUES (1, 'admin@ecotrack.com', 'ADMIN', '12345678');
SELECT changes();

INSERT INTO "TB_USUARIO" ("id_usuario", "login", "role", "senha")
VALUES (2, 'operador@ecotrack.com', 'OPERADOR', '12345678');
SELECT changes();

INSERT INTO "TB_USUARIO" ("id_usuario", "login", "role", "senha")
VALUES (3, 'gestor@ecotrack.com', 'OPERADOR', '12345678');
SELECT changes();

INSERT INTO "TB_USUARIO" ("id_usuario", "login", "role", "senha")
VALUES (4, 'cidadao@ecotrack.com', 'CIDADAO', '12345678');
SELECT changes();


INSERT INTO "TB_PONTO_COLETA" ("id_ponto", "capacidade_kg", "id_tipo_residuo", "limite_alerta_kg", "localizacao", "nome", "status", "volume_atual_kg")
VALUES (1, '500.0', 1, '400.0', 'Av. Paulista, 1000 - Bela Vista, São Paulo', 'Ecoponto Central - Plásticos', 'ATIVO', '150.0');
SELECT changes();

INSERT INTO "TB_PONTO_COLETA" ("id_ponto", "capacidade_kg", "id_tipo_residuo", "limite_alerta_kg", "localizacao", "nome", "status", "volume_atual_kg")
VALUES (2, '400.0', 2, '320.0', 'Av. Paulista, 1000 - Bela Vista, São Paulo', 'Ecoponto Central - Papel e Papelão', 'ATIVO', '80.0');
SELECT changes();

INSERT INTO "TB_PONTO_COLETA" ("id_ponto", "capacidade_kg", "id_tipo_residuo", "limite_alerta_kg", "localizacao", "nome", "status", "volume_atual_kg")
VALUES (3, '600.0', 3, '480.0', 'Av. Pedro Álvares Cabral, s/n - Portão 3', 'Ecoponto Parque Ibirapuera - Vidros', 'CHEIO', '480.0');
SELECT changes();

INSERT INTO "TB_PONTO_COLETA" ("id_ponto", "capacidade_kg", "id_tipo_residuo", "limite_alerta_kg", "localizacao", "nome", "status", "volume_atual_kg")
VALUES (4, '250.0', 6, '200.0', 'Av. Lins de Vasconcelos, 1222 - Aclimação', 'Ecoponto Campus FIAP - Eletrônicos', 'ATIVO', '35.0');
SELECT changes();


INSERT INTO "TB_COLETA" ("id_coleta", "data_coleta", "data_solicitacao", "id_ponto", "quantidade_coletada_kg", "status")
VALUES (1, NULL, '2026-11-19 12:00:00', 3, NULL, 'SOLICITADA');
SELECT changes();

INSERT INTO "TB_COLETA" ("id_coleta", "data_coleta", "data_solicitacao", "id_ponto", "quantidade_coletada_kg", "status")
VALUES (2, '2026-11-11 12:00:00', '2026-11-10 12:00:00', 1, '380.0', 'REALIZADA');
SELECT changes();

INSERT INTO "TB_COLETA" ("id_coleta", "data_coleta", "data_solicitacao", "id_ponto", "quantidade_coletada_kg", "status")
VALUES (3, '2026-11-13 12:00:00', '2026-11-12 12:00:00', 2, '290.0', 'REALIZADA');
SELECT changes();

INSERT INTO "TB_COLETA" ("id_coleta", "data_coleta", "data_solicitacao", "id_ponto", "quantidade_coletada_kg", "status")
VALUES (4, NULL, '2026-11-05 12:00:00', 4, NULL, 'CANCELADA');
SELECT changes();


INSERT INTO "TB_DESCARTE" ("id_descarte", "data_descarte", "descarte_correto", "id_ponto", "id_tipo_residuo", "quantidade_kg")
VALUES (1, '2026-11-17 12:00:00', 'S', 1, 1, '15.5');
SELECT changes();

INSERT INTO "TB_DESCARTE" ("id_descarte", "data_descarte", "descarte_correto", "id_ponto", "id_tipo_residuo", "quantidade_kg")
VALUES (2, '2026-11-18 12:00:00', 'S', 2, 2, '8.2');
SELECT changes();

INSERT INTO "TB_DESCARTE" ("id_descarte", "data_descarte", "descarte_correto", "id_ponto", "id_tipo_residuo", "quantidade_kg")
VALUES (3, '2026-11-19 12:00:00', 'N', 3, 1, '3.0');
SELECT changes();

INSERT INTO "TB_DESCARTE" ("id_descarte", "data_descarte", "descarte_correto", "id_ponto", "id_tipo_residuo", "quantidade_kg")
VALUES (4, '2026-11-20 12:00:00', 'S', 4, 6, '12.0');
SELECT changes();


INSERT INTO "TB_NOTIFICACAO" ("id_notificacao", "data_criacao", "id_descarte", "id_ponto", "mensagem", "status_envio", "tipo_notificacao")
VALUES (1, '2026-11-19 12:00:00', NULL, 3, 'Alerta automático: O ponto Ecoponto Parque Ibirapuera - Vidros atingiu o limite de 480.00 kg. Coleta solicitada.', 'PENDENTE', 'LIMITE_ATINGIDO');
SELECT changes();

INSERT INTO "TB_NOTIFICACAO" ("id_notificacao", "data_criacao", "id_descarte", "id_ponto", "mensagem", "status_envio", "tipo_notificacao")
VALUES (3, '2026-11-11 12:00:00', NULL, 1, 'A coleta do Ecoponto Central - Plásticos foi concluída com sucesso. 380.00 kg recolhidos.', 'ENVIADO', 'COLETA_CONCLUIDA');
SELECT changes();

INSERT INTO "TB_NOTIFICACAO" ("id_notificacao", "data_criacao", "id_descarte", "id_ponto", "mensagem", "status_envio", "tipo_notificacao")
VALUES (4, '2026-11-20 12:00:00', NULL, 4, 'Ecoponto Campus FIAP - Eletrônicos em monitoramento preventivo de capacidade.', 'PENDENTE', 'ALERTA_CAPACIDADE');
SELECT changes();

INSERT INTO "TB_NOTIFICACAO" ("id_notificacao", "data_criacao", "id_descarte", "id_ponto", "mensagem", "status_envio", "tipo_notificacao")
VALUES (2, '2026-11-19 12:00:00', 3, 3, 'Atenção: Registro de descarte incorreto no Ecoponto Parque Ibirapuera - Vidros. Material depositado não condiz com o tipo do ponto.', 'ENVIADO', 'DESCARTE_INCORRETO');
SELECT changes();


CREATE INDEX "IDX_TB_COLETA_PONTO" ON "TB_COLETA" ("id_ponto");

CREATE INDEX "IDX_TB_COLETA_STATUS" ON "TB_COLETA" ("status");

CREATE INDEX "IDX_TB_DESCARTE_CORRETO" ON "TB_DESCARTE" ("descarte_correto");

CREATE INDEX "IDX_TB_DESCARTE_DATA" ON "TB_DESCARTE" ("data_descarte");

CREATE INDEX "IDX_TB_DESCARTE_PONTO" ON "TB_DESCARTE" ("id_ponto");

CREATE INDEX "IX_TB_DESCARTE_id_tipo_residuo" ON "TB_DESCARTE" ("id_tipo_residuo");

CREATE INDEX "IDX_TB_NOTIFICACAO_PONTO" ON "TB_NOTIFICACAO" ("id_ponto");

CREATE INDEX "IDX_TB_NOTIFICACAO_STATUS" ON "TB_NOTIFICACAO" ("status_envio");

CREATE INDEX "IX_TB_NOTIFICACAO_id_descarte" ON "TB_NOTIFICACAO" ("id_descarte");

CREATE INDEX "IDX_TB_PONTO_COLETA_STATUS" ON "TB_PONTO_COLETA" ("status");

CREATE INDEX "IDX_TB_PONTO_COLETA_TIPO" ON "TB_PONTO_COLETA" ("id_tipo_residuo");

CREATE UNIQUE INDEX "IDX_TB_TIPO_RESIDUO_NOME" ON "TB_TIPO_RESIDUO" ("nome");

CREATE UNIQUE INDEX "IDX_TB_USUARIO_LOGIN" ON "TB_USUARIO" ("login");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261127230710_InitialCreateEsgSchema', '8.0.11');

COMMIT;

