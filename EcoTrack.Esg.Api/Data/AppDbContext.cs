using EcoTrack.Esg.Api.Models;
using EcoTrack.Esg.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace EcoTrack.Esg.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TipoResiduoModel> TiposResiduos => Set<TipoResiduoModel>();
    public DbSet<PontoColetaModel> PontosColeta => Set<PontoColetaModel>();
    public DbSet<DescarteModel> Descartes => Set<DescarteModel>();
    public DbSet<ColetaModel> Coletas => Set<ColetaModel>();
    public DbSet<NotificacaoModel> Notificacoes => Set<NotificacaoModel>();
    public DbSet<UsuarioModel> Usuarios => Set<UsuarioModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TipoResiduoModel>(entity =>
        {
            entity.HasIndex(e => e.Nome).IsUnique().HasDatabaseName("IDX_TB_TIPO_RESIDUO_NOME");
        });

        modelBuilder.Entity<PontoColetaModel>(entity =>
        {
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(15);
            entity.HasIndex(e => e.Status).HasDatabaseName("IDX_TB_PONTO_COLETA_STATUS");
            entity.HasIndex(e => e.IdTipoResiduo).HasDatabaseName("IDX_TB_PONTO_COLETA_TIPO");

            entity.HasOne(e => e.TipoResiduo)
                  .WithMany(t => t.PontosColeta)
                  .HasForeignKey(e => e.IdTipoResiduo)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DescarteModel>(entity =>
        {
            entity.HasIndex(e => e.IdPonto).HasDatabaseName("IDX_TB_DESCARTE_PONTO");
            entity.HasIndex(e => e.DescarteCorreto).HasDatabaseName("IDX_TB_DESCARTE_CORRETO");
            entity.HasIndex(e => e.DataDescarte).HasDatabaseName("IDX_TB_DESCARTE_DATA");

            entity.HasOne(e => e.PontoColeta)
                  .WithMany(p => p.Descartes)
                  .HasForeignKey(e => e.IdPonto)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.TipoResiduo)
                  .WithMany(t => t.Descartes)
                  .HasForeignKey(e => e.IdTipoResiduo)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ColetaModel>(entity =>
        {
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(15);
            entity.HasIndex(e => e.Status).HasDatabaseName("IDX_TB_COLETA_STATUS");
            entity.HasIndex(e => e.IdPonto).HasDatabaseName("IDX_TB_COLETA_PONTO");

            entity.HasOne(e => e.PontoColeta)
                  .WithMany(p => p.Coletas)
                  .HasForeignKey(e => e.IdPonto)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<NotificacaoModel>(entity =>
        {
            entity.Property(e => e.StatusEnvio).HasConversion<string>().HasMaxLength(15);
            entity.Property(e => e.TipoNotificacao).HasConversion<string>().HasMaxLength(30);
            entity.HasIndex(e => e.StatusEnvio).HasDatabaseName("IDX_TB_NOTIFICACAO_STATUS");
            entity.HasIndex(e => e.IdPonto).HasDatabaseName("IDX_TB_NOTIFICACAO_PONTO");

            entity.HasOne(e => e.PontoColeta)
                  .WithMany(p => p.Notificacoes)
                  .HasForeignKey(e => e.IdPonto)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UsuarioModel>(entity =>
        {
            entity.HasIndex(e => e.Login).IsUnique().HasDatabaseName("IDX_TB_USUARIO_LOGIN");
            entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(20);
        });

        // Seed Data incorporado no modelo do EF Core para geração automática nas Migrations
        var seedDate = new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<UsuarioModel>().HasData(
            new UsuarioModel { Id = 1, Login = "admin@ecotrack.com", Senha = "12345678", Role = UserRole.ADMIN },
            new UsuarioModel { Id = 2, Login = "operador@ecotrack.com", Senha = "12345678", Role = UserRole.OPERADOR },
            new UsuarioModel { Id = 3, Login = "gestor@ecotrack.com", Senha = "12345678", Role = UserRole.OPERADOR },
            new UsuarioModel { Id = 4, Login = "cidadao@ecotrack.com", Senha = "12345678", Role = UserRole.CIDADAO }
        );

        modelBuilder.Entity<TipoResiduoModel>().HasData(
            new TipoResiduoModel { Id = 1, Nome = "Plástico", Reciclavel = "S", DestinacaoCorreta = "Encaminhar para triagem de polímeros (PEAD, PET, PP) e reciclagem mecânica." },
            new TipoResiduoModel { Id = 2, Nome = "Papel e Papelão", Reciclavel = "S", DestinacaoCorreta = "Armazenar seco e limpo para desfibramento e fabricação de novas embalagens." },
            new TipoResiduoModel { Id = 3, Nome = "Vidro", Reciclavel = "S", DestinacaoCorreta = "Separar por coloração para moagem e fundição em novos frascos e garrafas 100% recicláveis." },
            new TipoResiduoModel { Id = 4, Nome = "Metal e Alumínio", Reciclavel = "S", DestinacaoCorreta = "Prensagem e encaminhamento para fundição secundária com 95% de economia energética." },
            new TipoResiduoModel { Id = 5, Nome = "Resíduo Orgânico", Reciclavel = "N", DestinacaoCorreta = "Destinar à compostagem termofílica ou biodigestão anaeróbica para produção de adubo e biogás." },
            new TipoResiduoModel { Id = 6, Nome = "Lixo Eletrônico", Reciclavel = "S", DestinacaoCorreta = "Desmontagem técnica para remoção de metais pesados e recuperação de metais nobres (ouro, cobre, prata)." }
        );

        modelBuilder.Entity<PontoColetaModel>().HasData(
            new PontoColetaModel { Id = 1, IdTipoResiduo = 1, Nome = "Ecoponto Central - Plásticos", Localizacao = "Av. Paulista, 1000 - Bela Vista, São Paulo", CapacidadeKg = 500.00m, LimiteAlertaKg = 400.00m, VolumeAtualKg = 150.00m, Status = StatusPonto.ATIVO },
            new PontoColetaModel { Id = 2, IdTipoResiduo = 2, Nome = "Ecoponto Central - Papel e Papelão", Localizacao = "Av. Paulista, 1000 - Bela Vista, São Paulo", CapacidadeKg = 400.00m, LimiteAlertaKg = 320.00m, VolumeAtualKg = 80.00m, Status = StatusPonto.ATIVO },
            new PontoColetaModel { Id = 3, IdTipoResiduo = 3, Nome = "Ecoponto Parque Ibirapuera - Vidros", Localizacao = "Av. Pedro Álvares Cabral, s/n - Portão 3", CapacidadeKg = 600.00m, LimiteAlertaKg = 480.00m, VolumeAtualKg = 480.00m, Status = StatusPonto.CHEIO },
            new PontoColetaModel { Id = 4, IdTipoResiduo = 6, Nome = "Ecoponto Campus FIAP - Eletrônicos", Localizacao = "Av. Lins de Vasconcelos, 1222 - Aclimação", CapacidadeKg = 250.00m, LimiteAlertaKg = 200.00m, VolumeAtualKg = 35.00m, Status = StatusPonto.ATIVO }
        );

        modelBuilder.Entity<DescarteModel>().HasData(
            new DescarteModel { Id = 1, IdPonto = 1, IdTipoResiduo = 1, QuantidadeKg = 15.50m, DataDescarte = seedDate.AddDays(-3), DescarteCorreto = "S" },
            new DescarteModel { Id = 2, IdPonto = 2, IdTipoResiduo = 2, QuantidadeKg = 8.20m, DataDescarte = seedDate.AddDays(-2), DescarteCorreto = "S" },
            new DescarteModel { Id = 3, IdPonto = 3, IdTipoResiduo = 1, QuantidadeKg = 3.00m, DataDescarte = seedDate.AddDays(-1), DescarteCorreto = "N" },
            new DescarteModel { Id = 4, IdPonto = 4, IdTipoResiduo = 6, QuantidadeKg = 12.00m, DataDescarte = seedDate, DescarteCorreto = "S" }
        );

        modelBuilder.Entity<ColetaModel>().HasData(
            new ColetaModel { Id = 1, IdPonto = 3, DataSolicitacao = seedDate.AddDays(-1), DataColeta = null, QuantidadeColetadaKg = null, Status = StatusColeta.SOLICITADA },
            new ColetaModel { Id = 2, IdPonto = 1, DataSolicitacao = seedDate.AddDays(-10), DataColeta = seedDate.AddDays(-9), QuantidadeColetadaKg = 380.00m, Status = StatusColeta.REALIZADA },
            new ColetaModel { Id = 3, IdPonto = 2, DataSolicitacao = seedDate.AddDays(-8), DataColeta = seedDate.AddDays(-7), QuantidadeColetadaKg = 290.00m, Status = StatusColeta.REALIZADA },
            new ColetaModel { Id = 4, IdPonto = 4, DataSolicitacao = seedDate.AddDays(-15), DataColeta = null, QuantidadeColetadaKg = null, Status = StatusColeta.CANCELADA }
        );

        modelBuilder.Entity<NotificacaoModel>().HasData(
            new NotificacaoModel { Id = 1, IdPonto = 3, IdDescarte = null, TipoNotificacao = TipoNotificacao.LIMITE_ATINGIDO, Mensagem = "Alerta automático: O ponto Ecoponto Parque Ibirapuera - Vidros atingiu o limite de 480.00 kg. Coleta solicitada.", DataCriacao = seedDate.AddDays(-1), StatusEnvio = StatusNotificacao.PENDENTE },
            new NotificacaoModel { Id = 2, IdPonto = 3, IdDescarte = 3, TipoNotificacao = TipoNotificacao.DESCARTE_INCORRETO, Mensagem = "Atenção: Registro de descarte incorreto no Ecoponto Parque Ibirapuera - Vidros. Material depositado não condiz com o tipo do ponto.", DataCriacao = seedDate.AddDays(-1), StatusEnvio = StatusNotificacao.ENVIADO },
            new NotificacaoModel { Id = 3, IdPonto = 1, IdDescarte = null, TipoNotificacao = TipoNotificacao.COLETA_CONCLUIDA, Mensagem = "A coleta do Ecoponto Central - Plásticos foi concluída com sucesso. 380.00 kg recolhidos.", DataCriacao = seedDate.AddDays(-9), StatusEnvio = StatusNotificacao.ENVIADO },
            new NotificacaoModel { Id = 4, IdPonto = 4, IdDescarte = null, TipoNotificacao = TipoNotificacao.ALERTA_CAPACIDADE, Mensagem = "Ecoponto Campus FIAP - Eletrônicos em monitoramento preventivo de capacidade.", DataCriacao = seedDate, StatusEnvio = StatusNotificacao.PENDENTE }
        );
    }
}

