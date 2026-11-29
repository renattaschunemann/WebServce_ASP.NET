-- ==============================================================================
-- V1: Criação de Sequences e Tabelas do Modelo ESG Gestão de Resíduos
-- ==============================================================================

-- Sequences para geração de chaves primárias no Oracle
CREATE SEQUENCE SEQ_TIPO_RESIDUO START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_PONTO_COLETA START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_DESCARTE START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_COLETA START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_NOTIFICACAO START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_USUARIO START WITH 1 INCREMENT BY 1 NOCACHE;

-- 1. Catálogo de Tipos de Resíduos
CREATE TABLE TIPO_RESIDUO (
    id_tipo_residuo     NUMBER(19)          NOT NULL,
    nome                VARCHAR2(60)        NOT NULL,
    reciclavel          CHAR(1)             NOT NULL,
    destinacao_correta  VARCHAR2(200)       NOT NULL,
    CONSTRAINT pk_tipo_residuo PRIMARY KEY (id_tipo_residuo),
    CONSTRAINT uq_tipo_residuo_nome UNIQUE (nome),
    CONSTRAINT ck_tipo_residuo_reciclavel CHECK (reciclavel IN ('S', 'N'))
);

-- 2. Pontos de Coleta (Contêineres)
CREATE TABLE PONTO_COLETA (
    id_ponto            NUMBER(19)          NOT NULL,
    id_tipo_residuo     NUMBER(19)          NOT NULL,
    nome                VARCHAR2(80)        NOT NULL,
    localizacao         VARCHAR2(150)       NOT NULL,
    capacidade_kg       NUMBER(10,2)        NOT NULL,
    limite_alerta_kg    NUMBER(10,2)        NOT NULL,
    volume_atual_kg     NUMBER(10,2)        DEFAULT 0 NOT NULL,
    status              VARCHAR2(10)        DEFAULT 'ATIVO' NOT NULL,
    CONSTRAINT pk_ponto_coleta PRIMARY KEY (id_ponto),
    CONSTRAINT fk_ponto_tipo FOREIGN KEY (id_tipo_residuo) REFERENCES TIPO_RESIDUO(id_tipo_residuo),
    CONSTRAINT ck_ponto_status CHECK (status IN ('ATIVO', 'CHEIO', 'INATIVO'))
);

-- 3. Registro de Descartes
CREATE TABLE DESCARTE (
    id_descarte         NUMBER(19)          NOT NULL,
    id_ponto            NUMBER(19)          NOT NULL,
    id_tipo_residuo     NUMBER(19)          NOT NULL,
    quantidade_kg       NUMBER(10,2)        NOT NULL,
    data_descarte       DATE                DEFAULT SYSDATE NOT NULL,
    descarte_correto    CHAR(1)             NOT NULL,
    CONSTRAINT pk_descarte PRIMARY KEY (id_descarte),
    CONSTRAINT fk_descarte_ponto FOREIGN KEY (id_ponto) REFERENCES PONTO_COLETA(id_ponto),
    CONSTRAINT fk_descarte_tipo FOREIGN KEY (id_tipo_residuo) REFERENCES TIPO_RESIDUO(id_tipo_residuo),
    CONSTRAINT ck_descarte_correto CHECK (descarte_correto IN ('S', 'N'))
);

-- 4. Solicitação e Execução de Coletas
CREATE TABLE COLETA (
    id_coleta               NUMBER(19)      NOT NULL,
    id_ponto                NUMBER(19)      NOT NULL,
    data_solicitacao        DATE            DEFAULT SYSDATE NOT NULL,
    data_coleta             DATE,
    quantidade_coletada_kg  NUMBER(10,2),
    status                  VARCHAR2(12)    DEFAULT 'SOLICITADA' NOT NULL,
    CONSTRAINT pk_coleta PRIMARY KEY (id_coleta),
    CONSTRAINT fk_coleta_ponto FOREIGN KEY (id_ponto) REFERENCES PONTO_COLETA(id_ponto),
    CONSTRAINT ck_coleta_status CHECK (status IN ('SOLICITADA', 'REALIZADA', 'CANCELADA'))
);

-- 5. Notificações e Alertas Automáticos
CREATE TABLE NOTIFICACAO (
    id_notificacao      NUMBER(19)          NOT NULL,
    id_ponto            NUMBER(19)          NOT NULL,
    id_descarte         NUMBER(19),
    tipo_notificacao    VARCHAR2(30)        NOT NULL,
    mensagem            VARCHAR2(400)       NOT NULL,
    data_criacao        DATE                DEFAULT SYSDATE NOT NULL,
    status_envio        VARCHAR2(10)        DEFAULT 'PENDENTE' NOT NULL,
    CONSTRAINT pk_notificacao PRIMARY KEY (id_notificacao),
    CONSTRAINT fk_notif_ponto FOREIGN KEY (id_ponto) REFERENCES PONTO_COLETA(id_ponto),
    CONSTRAINT fk_notif_descarte FOREIGN KEY (id_descarte) REFERENCES DESCARTE(id_descarte) ON DELETE SET NULL,
    CONSTRAINT ck_notif_status CHECK (status_envio IN ('PENDENTE', 'ENVIADO'))
);

-- 6. Tabela de Usuários para Autenticação Spring Security
CREATE TABLE TB_USUARIO (
    id_usuario          NUMBER(19)          NOT NULL,
    login               VARCHAR2(100)       NOT NULL,
    senha               VARCHAR2(255)       NOT NULL,
    role                VARCHAR2(20)        NOT NULL,
    CONSTRAINT pk_tb_usuario PRIMARY KEY (id_usuario),
    CONSTRAINT uq_tb_usuario_login UNIQUE (login),
    CONSTRAINT ck_tb_usuario_role CHECK (role IN ('ADMIN', 'OPERADOR', 'CIDADAO'))
);
