-- ==============================================================================
-- V5: Padronização dos Nomes das Tabelas com Prefixo TB_
-- ==============================================================================

-- 1. Renomeação das tabelas de domínio para o padrão TB_*
RENAME TIPO_RESIDUO TO TB_TIPO_RESIDUO;
RENAME PONTO_COLETA TO TB_PONTO_COLETA;
RENAME DESCARTE     TO TB_DESCARTE;
RENAME COLETA       TO TB_COLETA;
RENAME NOTIFICACAO  TO TB_NOTIFICACAO;

-- (TB_USUARIO já está no padrão TB_*)
