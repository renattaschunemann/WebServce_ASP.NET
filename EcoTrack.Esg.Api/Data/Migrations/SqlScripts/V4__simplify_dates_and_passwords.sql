-- ==============================================================================
-- V4: Simplificação das Colunas de Data (TIMESTAMP -> DATE) e Senhas de 8 Dígitos
-- ==============================================================================

-- 1. DESCARTE: converter DATA_DESCARTE de TIMESTAMP para DATE (sem frações de segundo)
ALTER TABLE DESCARTE ADD (data_descarte_dt DATE);
UPDATE DESCARTE SET data_descarte_dt = CAST(data_descarte AS DATE);
ALTER TABLE DESCARTE DROP COLUMN data_descarte;
ALTER TABLE DESCARTE RENAME COLUMN data_descarte_dt TO data_descarte;
ALTER TABLE DESCARTE MODIFY data_descarte DEFAULT SYSDATE NOT NULL;

-- 2. COLETA: converter DATA_SOLICITACAO e DATA_COLETA de TIMESTAMP para DATE
ALTER TABLE COLETA ADD (data_solicitacao_dt DATE, data_coleta_dt DATE);
UPDATE COLETA SET data_solicitacao_dt = CAST(data_solicitacao AS DATE), data_coleta_dt = CAST(data_coleta AS DATE);
ALTER TABLE COLETA DROP (data_solicitacao, data_coleta);
ALTER TABLE COLETA RENAME COLUMN data_solicitacao_dt TO data_solicitacao;
ALTER TABLE COLETA RENAME COLUMN data_coleta_dt TO data_coleta;
ALTER TABLE COLETA MODIFY data_solicitacao DEFAULT SYSDATE NOT NULL;

-- 3. NOTIFICACAO: converter DATA_CRIACAO de TIMESTAMP para DATE
ALTER TABLE NOTIFICACAO ADD (data_criacao_dt DATE);
UPDATE NOTIFICACAO SET data_criacao_dt = CAST(data_criacao AS DATE);
ALTER TABLE NOTIFICACAO DROP COLUMN data_criacao;
ALTER TABLE NOTIFICACAO RENAME COLUMN data_criacao_dt TO data_criacao;
ALTER TABLE NOTIFICACAO MODIFY data_criacao DEFAULT SYSDATE NOT NULL;

-- 4. TB_USUARIO: simplificar senhas no banco para 8 dígitos ('12345678')
UPDATE TB_USUARIO SET senha = '12345678';
