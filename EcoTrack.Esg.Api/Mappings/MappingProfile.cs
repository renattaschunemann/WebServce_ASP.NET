using AutoMapper;
using EcoTrack.Esg.Api.Models;
using EcoTrack.Esg.Api.ViewModels.Coleta;
using EcoTrack.Esg.Api.ViewModels.Descarte;
using EcoTrack.Esg.Api.ViewModels.Notificacao;
using EcoTrack.Esg.Api.ViewModels.PontoColeta;
using EcoTrack.Esg.Api.ViewModels.Residuo;

namespace EcoTrack.Esg.Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<TipoResiduoModel, TipoResiduoViewModel>();
        CreateMap<TipoResiduoCreateViewModel, TipoResiduoModel>()
            .ForMember(d => d.Nome, opt => opt.MapFrom(s => s.Nome.Trim()))
            .ForMember(d => d.Reciclavel, opt => opt.MapFrom(s => s.Reciclavel.ToUpperInvariant()))
            .ForMember(d => d.DestinacaoCorreta, opt => opt.MapFrom(s => s.DestinacaoCorreta.Trim()));

        CreateMap<PontoColetaModel, PontoColetaViewModel>()
            .ForMember(d => d.NomeTipoResiduo, opt => opt.MapFrom(s => s.TipoResiduo != null ? s.TipoResiduo.Nome : string.Empty))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.PercentualOcupacao, opt => opt.MapFrom(s =>
                s.CapacidadeKg > 0 ? Math.Round((s.VolumeAtualKg * 100m) / s.CapacidadeKg, 2) : 0m));

        CreateMap<DescarteModel, DescarteViewModel>()
            .ForMember(d => d.NomePonto, opt => opt.MapFrom(s => s.PontoColeta != null ? s.PontoColeta.Nome : string.Empty))
            .ForMember(d => d.NomeTipoResiduo, opt => opt.MapFrom(s => s.TipoResiduo != null ? s.TipoResiduo.Nome : string.Empty));

        CreateMap<ColetaModel, ColetaViewModel>()
            .ForMember(d => d.NomePonto, opt => opt.MapFrom(s => s.PontoColeta != null ? s.PontoColeta.Nome : string.Empty))
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()));

        CreateMap<NotificacaoModel, NotificacaoViewModel>()
            .ForMember(d => d.NomePonto, opt => opt.MapFrom(s => s.PontoColeta != null ? s.PontoColeta.Nome : string.Empty))
            .ForMember(d => d.TipoNotificacao, opt => opt.MapFrom(s => s.TipoNotificacao.ToString()))
            .ForMember(d => d.StatusEnvio, opt => opt.MapFrom(s => s.StatusEnvio.ToString()));
    }
}

