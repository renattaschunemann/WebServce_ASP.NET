namespace EcoTrack.Esg.Api.ViewModels.Notificacao;

public class NotificacaoViewModel
{
    public long Id { get; set; }
    public long IdPonto { get; set; }
    public string NomePonto { get; set; } = string.Empty;
    public long? IdDescarte { get; set; }
    public string TipoNotificacao { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public string StatusEnvio { get; set; } = string.Empty;
}

