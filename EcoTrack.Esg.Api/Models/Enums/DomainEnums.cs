namespace EcoTrack.Esg.Api.Models.Enums;

public enum StatusPonto
{
    ATIVO,
    CHEIO,
    INATIVO
}

public enum StatusColeta
{
    SOLICITADA,
    REALIZADA,
    CANCELADA
}

public enum StatusNotificacao
{
    PENDENTE,
    ENVIADO
}

public enum TipoNotificacao
{
    LIMITE_ATINGIDO,
    DESTINACAO_INCORRETA,
    DESCARTE_INCORRETO,
    COLETA_REALIZADA,
    COLETA_CONCLUIDA,
    ALERTA_CAPACIDADE
}

public enum UserRole
{
    ADMIN,
    OPERADOR,
    CIDADAO
}

