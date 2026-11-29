-- ==============================================================================
-- V2: Criação de Índices em Chaves Estrangeiras e Consultas Frequentes
-- ==============================================================================

-- Índices em chaves estrangeiras (conforme justificado no documento PDF)
CREATE INDEX ix_ponto_tipo ON PONTO_COLETA (id_tipo_residuo);
CREATE INDEX ix_descarte_ponto ON DESCARTE (id_ponto);
CREATE INDEX ix_descarte_tipo ON DESCARTE (id_tipo_residuo);
CREATE INDEX ix_coleta_ponto_status ON COLETA (id_ponto, status);
CREATE INDEX ix_notif_ponto ON NOTIFICACAO (id_ponto);
CREATE INDEX ix_notif_descarte ON NOTIFICACAO (id_descarte);
