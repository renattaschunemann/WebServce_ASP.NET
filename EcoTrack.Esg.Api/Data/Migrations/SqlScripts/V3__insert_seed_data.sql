-- ==============================================================================
-- V3: Inserção de Dados Iniciais de Domínio (Seed Data)
-- Cada tabela contendo registros iniciais para validação e testes
-- ==============================================================================

-- 1. Catálogo de Tipos de Resíduos (6 registros)
INSERT INTO TIPO_RESIDUO (id_tipo_residuo, nome, reciclavel, destinacao_correta)
VALUES (SEQ_TIPO_RESIDUO.NEXTVAL, 'Plástico', 'S', 'Encaminhar para triagem de polímeros (PEAD, PET, PP) e reciclagem mecânica.');

INSERT INTO TIPO_RESIDUO (id_tipo_residuo, nome, reciclavel, destinacao_correta)
VALUES (SEQ_TIPO_RESIDUO.NEXTVAL, 'Papel e Papelão', 'S', 'Armazenar seco e limpo para desfibramento e fabricação de novas embalagens.');

INSERT INTO TIPO_RESIDUO (id_tipo_residuo, nome, reciclavel, destinacao_correta)
VALUES (SEQ_TIPO_RESIDUO.NEXTVAL, 'Vidro', 'S', 'Separar por coloração para moagem e fundição em novos frascos e garrafas 100% recicláveis.');

INSERT INTO TIPO_RESIDUO (id_tipo_residuo, nome, reciclavel, destinacao_correta)
VALUES (SEQ_TIPO_RESIDUO.NEXTVAL, 'Metal e Alumínio', 'S', 'Prensagem e encaminhamento para fundição secundária com 95% de economia energética.');

INSERT INTO TIPO_RESIDUO (id_tipo_residuo, nome, reciclavel, destinacao_correta)
VALUES (SEQ_TIPO_RESIDUO.NEXTVAL, 'Resíduo Orgânico', 'N', 'Destinar à compostagem termofílica ou biodigestão anaeróbica para produção de adubo e biogás.');

INSERT INTO TIPO_RESIDUO (id_tipo_residuo, nome, reciclavel, destinacao_correta)
VALUES (SEQ_TIPO_RESIDUO.NEXTVAL, 'Lixo Eletrônico', 'S', 'Desmontagem técnica para remoção de metais pesados e recuperação de metais nobres (ouro, cobre, prata).');

-- 2. Pontos de Coleta Seletiva (4 registros)
INSERT INTO PONTO_COLETA (id_ponto, id_tipo_residuo, nome, localizacao, capacidade_kg, limite_alerta_kg, volume_atual_kg, status)
VALUES (SEQ_PONTO_COLETA.NEXTVAL, 1, 'Ecoponto Central - Plásticos', 'Av. Paulista, 1000 - Bela Vista, São Paulo', 500.00, 400.00, 150.00, 'ATIVO');

INSERT INTO PONTO_COLETA (id_ponto, id_tipo_residuo, nome, localizacao, capacidade_kg, limite_alerta_kg, volume_atual_kg, status)
VALUES (SEQ_PONTO_COLETA.NEXTVAL, 2, 'Ecoponto Central - Papel e Papelão', 'Av. Paulista, 1000 - Bela Vista, São Paulo', 400.00, 320.00, 80.00, 'ATIVO');

INSERT INTO PONTO_COLETA (id_ponto, id_tipo_residuo, nome, localizacao, capacidade_kg, limite_alerta_kg, volume_atual_kg, status)
VALUES (SEQ_PONTO_COLETA.NEXTVAL, 3, 'Ecoponto Parque Ibirapuera - Vidros', 'Av. Pedro Álvares Cabral, s/n - Portão 3', 600.00, 480.00, 480.00, 'CHEIO');

INSERT INTO PONTO_COLETA (id_ponto, id_tipo_residuo, nome, localizacao, capacidade_kg, limite_alerta_kg, volume_atual_kg, status)
VALUES (SEQ_PONTO_COLETA.NEXTVAL, 6, 'Ecoponto Campus FIAP - Eletrônicos', 'Av. Lins de Vasconcelos, 1222 - Aclimação', 250.00, 200.00, 35.00, 'ATIVO');

-- 3. Registro de Descartes Iniciais (4 registros)
INSERT INTO DESCARTE (id_descarte, id_ponto, id_tipo_residuo, quantidade_kg, data_descarte, descarte_correto)
VALUES (SEQ_DESCARTE.NEXTVAL, 1, 1, 15.50, SYSDATE - 3, 'S');

INSERT INTO DESCARTE (id_descarte, id_ponto, id_tipo_residuo, quantidade_kg, data_descarte, descarte_correto)
VALUES (SEQ_DESCARTE.NEXTVAL, 2, 2, 8.20, SYSDATE - 2, 'S');

INSERT INTO DESCARTE (id_descarte, id_ponto, id_tipo_residuo, quantidade_kg, data_descarte, descarte_correto)
VALUES (SEQ_DESCARTE.NEXTVAL, 3, 1, 3.00, SYSDATE - 1, 'N');

INSERT INTO DESCARTE (id_descarte, id_ponto, id_tipo_residuo, quantidade_kg, data_descarte, descarte_correto)
VALUES (SEQ_DESCARTE.NEXTVAL, 4, 6, 12.00, SYSDATE, 'S');

-- 4. Histórico de Coletas Inicial (4 registros)
INSERT INTO COLETA (id_coleta, id_ponto, data_solicitacao, data_coleta, quantidade_coletada_kg, status)
VALUES (SEQ_COLETA.NEXTVAL, 3, SYSDATE - 1, NULL, NULL, 'SOLICITADA');

INSERT INTO COLETA (id_coleta, id_ponto, data_solicitacao, data_coleta, quantidade_coletada_kg, status)
VALUES (SEQ_COLETA.NEXTVAL, 1, SYSDATE - 10, SYSDATE - 9, 380.00, 'REALIZADA');

INSERT INTO COLETA (id_coleta, id_ponto, data_solicitacao, data_coleta, quantidade_coletada_kg, status)
VALUES (SEQ_COLETA.NEXTVAL, 2, SYSDATE - 8, SYSDATE - 7, 290.00, 'REALIZADA');

INSERT INTO COLETA (id_coleta, id_ponto, data_solicitacao, data_coleta, quantidade_coletada_kg, status)
VALUES (SEQ_COLETA.NEXTVAL, 4, SYSDATE - 15, NULL, NULL, 'CANCELADA');

-- 5. Notificações Iniciais (4 registros)
INSERT INTO NOTIFICACAO (id_notificacao, id_ponto, id_descarte, tipo_notificacao, mensagem, data_criacao, status_envio)
VALUES (SEQ_NOTIFICACAO.NEXTVAL, 3, NULL, 'LIMITE_ATINGIDO', 'Alerta automático: O ponto Ecoponto Parque Ibirapuera - Vidros atingiu o limite de 480.00 kg. Coleta solicitada.', SYSDATE - 1, 'PENDENTE');

INSERT INTO NOTIFICACAO (id_notificacao, id_ponto, id_descarte, tipo_notificacao, mensagem, data_criacao, status_envio)
VALUES (SEQ_NOTIFICACAO.NEXTVAL, 3, 3, 'DESCARTE_INCORRETO', 'Atenção: Registro de descarte incorreto no Ecoponto Parque Ibirapuera - Vidros. Material depositado não condiz com o tipo do ponto.', SYSDATE - 1, 'ENVIADO');

INSERT INTO NOTIFICACAO (id_notificacao, id_ponto, id_descarte, tipo_notificacao, mensagem, data_criacao, status_envio)
VALUES (SEQ_NOTIFICACAO.NEXTVAL, 1, NULL, 'COLETA_CONCLUIDA', 'A coleta do Ecoponto Central - Plásticos foi concluída com sucesso. 380.00 kg recolhidos.', SYSDATE - 9, 'ENVIADO');

INSERT INTO NOTIFICACAO (id_notificacao, id_ponto, id_descarte, tipo_notificacao, mensagem, data_criacao, status_envio)
VALUES (SEQ_NOTIFICACAO.NEXTVAL, 4, NULL, 'ALERTA_CAPACIDADE', 'Ecoponto Campus FIAP - Eletrônicos em monitoramento preventivo de capacidade.', SYSDATE, 'PENDENTE');
