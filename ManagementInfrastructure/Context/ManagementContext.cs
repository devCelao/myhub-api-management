using DomainObjects.Data;
using ManagementDomain.Entities.Identity;
using ManagementDomain.Entities.Invite;
using ManagementDomain.Entities.Organization;
using ManagementDomain.Entities.Profile;
using ManagementDomain.Entities.Subscription;
using MicroserviceCore.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ManagementInfrastructure.Context;

public class ManagementContext(DbContextOptions<ManagementContext> options,
                      IOptions<ConnectionSettings> connectionOptions) : DbContext(options), IUnitOfWork
{
    private string Schema { get; set; } = connectionOptions.Value.Schema;
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<TokenAtivacaoConta> TokensAtivacaoConta => Set<TokenAtivacaoConta>();
    public DbSet<ConviteUsuarioWorkspace> ConvitesUsuarioWorkspace => Set<ConviteUsuarioWorkspace>();
    public DbSet<UsuarioWorkspace> UsuariosWorkspace => Set<UsuarioWorkspace>();
    public DbSet<UsuarioWorkspacePerfil> UsuariosWorkspacePerfil => Set<UsuarioWorkspacePerfil>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<Assinatura> Assinaturas => Set<Assinatura>();
    public DbSet<Perfil> Perfis => Set<Perfil>();
    public DbSet<PerfilPermissao> PerfisPermissoes => Set<PerfilPermissao>();
    public DbSet<Permissao> Permissoes => Set<Permissao>();
    public DbSet<TokenConfirmaAcao> TokensConfirmaAcao => Set<TokenConfirmaAcao>();
    public async Task<bool> Commit() => await base.SaveChangesAsync() > 0;
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        base.OnModelCreating(modelBuilder);

        // Usuario
        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable(name: "Usuario");
            e.HasKey(x => x.IdUsuario);
            e.Property(x => x.NomeUsuario).HasMaxLength(255).IsRequired();
            e.Property(x => x.Email).HasMaxLength(255).IsRequired();
            e.Property(x => x.IndAceitaConvite).IsRequired();
            e.Property(x => x.Cpf).IsRequired();
            e.Property(x => x.ContaAtivada).IsRequired().HasDefaultValue(false);
            e.Property(x => x.DataAtivacao);
            
            // Relationships N:N através de UsuarioWorkspace
            e.HasMany(x => x.UsuarioWorkspace)
                .WithOne(i => i.Usuario)
                .HasForeignKey(i => i.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Relationship com TokenAtivacaoConta
            e.HasMany(x => x.TokensAtivacao)
                .WithOne(t => t.Usuario)
                .HasForeignKey(t => t.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.ContaAtivada);
        });
        
        // TokenAtivacaoConta
        modelBuilder.Entity<TokenAtivacaoConta>(e =>
        {
            e.ToTable("TokenAtivacaoConta");
            e.HasKey(x => x.IdToken);
            e.Property(x => x.IdUsuario).IsRequired();
            e.Property(x => x.Token).HasMaxLength(500).IsRequired();
            e.Property(x => x.DataCriacao).IsRequired();
            e.Property(x => x.DataExpiracao).IsRequired();
            e.Property(x => x.IsUsado).IsRequired().HasDefaultValue(false);
            e.Property(x => x.UsadoEm);
            e.Property(x => x.TentativasValidacao).IsRequired().HasDefaultValue(0);
            e.Property(x => x.IpOrigem).HasMaxLength(45);
            
            // Relationship
            e.HasOne(x => x.Usuario)
                .WithMany(u => u.TokensAtivacao)
                .HasForeignKey(x => x.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Indexes
            e.HasIndex(x => x.Token).IsUnique();
            e.HasIndex(x => x.IdUsuario);
            e.HasIndex(x => x.DataExpiracao);
            e.HasIndex(x => x.IsUsado);
        });

        // ConviteUsuarioWorkspace
        modelBuilder.Entity<ConviteUsuarioWorkspace>(e =>
        {
            e.ToTable(name: "ConviteUsuarioWorkspace");
            e.HasKey(x => x.IdConvite);
            e.Property(x => x.IdWorkspace).IsRequired();
            e.Property(x => x.IdPerfil).IsRequired();
            e.Property(x => x.Email).HasMaxLength(255).IsRequired();
            e.Property(x => x.Token).HasMaxLength(500).IsRequired();
            e.Property(x => x.StatusConvite).IsRequired();
            e.Property(x => x.TokenCreatedAt).IsRequired();
            e.Property(x => x.TokenExpiresAt).IsRequired();
            e.Property(x => x.IsUsed).IsRequired().HasDefaultValue(false);
            e.Property(x => x.UsedAt);

            // Relationships N:N através de UsuarioWorkspace
            e.HasOne(x => x.Workspace)
                .WithMany(i => i.Convites)
                .HasForeignKey(i => i.IdWorkspace)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            e.HasIndex(x => new { x.IdWorkspace, x.Email }).IsUnique();
            e.HasIndex(x => x.Token);
            e.HasIndex(x => x.StatusConvite);
            e.HasIndex(x => x.IsUsed);
            e.HasIndex(x => x.TokenExpiresAt);
        });

        // UsuarioWorkspace - Tabela de junção N:N
        modelBuilder.Entity<UsuarioWorkspace>(e =>
        {
            e.ToTable("UsuarioWorkspace");
            e.HasKey(x => x.IdUsuarioWorkspace);
            e.Property(x => x.IdWorkspace).IsRequired();
            e.Property(x => x.IdUsuario).IsRequired();
            e.Property(x => x.IndAtivo).IsRequired();
            e.Property(x => x.IndAdmin).IsRequired();
            e.Property(x => x.DataCriacao).IsRequired();
            e.Property(x => x.StatusVinculo).IsRequired();
            e.Property(x => x.IndPadrao).IsRequired().HasDefaultValue(false);

            // Relationships
            e.HasOne(x => x.Usuario)
                .WithMany(u => u.UsuarioWorkspace)
                .HasForeignKey(x => x.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Workspace)
                .WithMany(g => g.Usuarios)
                .HasForeignKey(x => x.IdWorkspace)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            e.HasIndex(x => new { x.IdUsuario, x.IdWorkspace }).IsUnique();
            e.HasIndex(x => x.IdUsuario);
            e.HasIndex(x => x.IdWorkspace);
            e.HasIndex(x => x.IndAtivo);
            e.HasIndex(x => x.StatusVinculo);
            e.HasIndex(x => x.IndPadrao);
        });

        // UsuarioWorkspacePerfil
        modelBuilder.Entity<UsuarioWorkspacePerfil>(e =>
        {
            e.ToTable("UsuarioWorkspacePerfil");
            e.HasKey(x => new { x.IdUsuarioWorkspace, x.IdPerfil });
            e.Property(x => x.IdUsuarioWorkspace).IsRequired();
            e.Property(x => x.IdPerfil).IsRequired();
            e.Property(x => x.DataAtribuicao).IsRequired();

            // Relationships
            e.HasOne(x => x.UsuarioWorkspace)
                .WithMany(u => u.Perfis)
                .HasForeignKey(x => x.IdUsuarioWorkspace)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Perfil)
                .WithMany(g => g.Usuarios)
                .HasForeignKey(x => x.IdPerfil)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            e.HasIndex(x => x.IdPerfil);
            e.HasIndex(x => x.DataAtribuicao);
        });

        // Workspace
        modelBuilder.Entity<Workspace>(e =>
        {
            e.ToTable("Workspace");
            e.HasKey(x => x.IdWorkspace);
            e.Property(x => x.IdWorkspacePai).IsRequired(false);
            e.Property(x => x.NomeWorkspace).HasMaxLength(255).IsRequired();
            e.Property(x => x.Slug).IsRequired();
            e.Property(x => x.Dominio).IsRequired(false);
            e.Property(x => x.Plano).IsRequired();
            e.Property(x => x.LimiteFiliais).IsRequired().HasDefaultValue(0);
            e.Property(x => x.IndAtivo).IsRequired().HasDefaultValue(true);
            e.Property(x => x.DataCriacao).IsRequired();

            // Ignora a propriedade de navegação Assinatura para evitar foreign key automática
            e.Ignore(x => x.Assinatura);

            // Self-referencing relationship para hierarquia matriz/filial
            e.HasOne(x => x.WorkspaceMatriz)
                .WithMany(g => g.WorkspaceFiliais)
                .HasForeignKey(x => x.IdWorkspacePai)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            e.HasIndex(x => x.Slug).IsUnique();
            e.HasIndex(x => x.IdWorkspacePai);
            e.HasIndex(x => x.IndAtivo);
        });

        // Assinatura
        modelBuilder.Entity<Assinatura>(e =>
        {
            e.ToTable("Assinatura");
            e.HasKey(x => x.IdAssinatura);
            e.Property(x => x.IdWorkspace).IsRequired();
            e.Property(x => x.CodPlano).HasMaxLength(50).IsRequired();
            e.Property(x => x.DataInicio).IsRequired();
            e.Property(x => x.DataFim).IsRequired(false);
            e.Property(x => x.IndAssinaturaAtiva).IsRequired();

            // Relationship com Workspace
            e.HasOne(x => x.Workspace)
                .WithMany()
                .HasForeignKey(x => x.IdWorkspace)
                .OnDelete(DeleteBehavior.Cascade);
            // Indexes
            e.HasIndex(x => x.CodPlano);
            e.HasIndex(x => x.IndAssinaturaAtiva);
        });

        // Perfil
        modelBuilder.Entity<Perfil>(e =>
        {
            e.ToTable("Perfil");
            e.HasKey(x => x.IdPerfil);
            e.Property(x => x.IdWorkspace).IsRequired();
            e.Property(x => x.TituloPerfil).HasMaxLength(100).IsRequired();
            e.Property(x => x.Descricao).IsRequired(false);
            e.Property(x => x.Posicao).IsRequired();
            e.Property(x => x.Cor).IsRequired(false);
            e.Property(x => x.Destacavel).IsRequired().HasDefaultValue(false);

            // Relationship com Workspace
            e.HasOne(x => x.Workspace)
                .WithMany(w => w.Perfis)
                .HasForeignKey(x => x.IdWorkspace)
                .OnDelete(DeleteBehavior.Cascade);
            
            // Relationships N:N
            e.HasMany(x => x.PerfilPermissao)
                .WithOne(s => s.Perfil)
                .HasForeignKey(s => s.IdPerfil)
                .OnDelete(DeleteBehavior.Cascade);
                
            e.HasMany(x => x.Usuarios)
                .WithOne(i => i.Perfil)
                .HasForeignKey(i => i.IdPerfil)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(x => x.Convites)
                .WithOne(i => i.Perfil)
                .HasForeignKey(i => i.IdPerfil)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            e.HasIndex(x => new {x.IdWorkspace, x.TituloPerfil }).IsUnique();
            e.HasIndex(x => new { x.IdWorkspace, x.Posicao });
        });

        // PerfilPermissao - Tabela de junção N:N
        modelBuilder.Entity<PerfilPermissao>(e =>
        {
            e.ToTable("PerfilPermissao");
            e.HasKey(x => new { x.IdPerfil, x.IdPermissao }); // Chave composta
            
            // Relationships
            e.HasOne(x => x.Permissao)
                .WithMany(i => i.PerfilPermissao)
                .HasForeignKey(x => x.IdPermissao)
                .OnDelete(DeleteBehavior.Cascade);
                
            e.HasOne(x => x.Perfil)
                .WithMany(p => p.PerfilPermissao)
                .HasForeignKey(x => x.IdPerfil)
                .OnDelete(DeleteBehavior.Restrict);

        });

        // Permissao
        modelBuilder.Entity<Permissao>(e =>
        {
            e.ToTable("Permissao");
            e.HasKey(x => x.IdPermissao); // Chave composta
            e.Property(x => x.IdPermissao).IsRequired(true);
            e.Property(x => x.NomePermissao).IsRequired(true);
            e.Property(x => x.Descricao).IsRequired(false);


            // Indexes
            e.HasIndex(x => x.IdPermissao);
            e.HasIndex(x => x.NomePermissao);
            e.HasIndex(x => x.Descricao);
        });

        // TokenConfirmaAcao
        modelBuilder.Entity<TokenConfirmaAcao>(e =>
        {
            e.ToTable("TokenConfirmaAcao");
            e.HasKey(x => x.IdToken);
            e.Property(x => x.IdWorkspace).IsRequired();
            e.Property(x => x.IdUsuario).IsRequired();
            e.Property(x => x.TipoAcao).IsRequired();
            e.Property(x => x.Token).HasMaxLength(100).IsRequired();
            e.Property(x => x.DadosAcao).IsRequired();
            e.Property(x => x.DataCriacao).IsRequired();
            e.Property(x => x.DataExpiracao).IsRequired();
            e.Property(x => x.IsUsado).IsRequired().HasDefaultValue(false);
            e.Property(x => x.UsadoEm).IsRequired(false);

            // Relationship com Workspace
            e.HasOne(x => x.Workspace)
                .WithMany()
                .HasForeignKey(x => x.IdWorkspace)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            e.HasIndex(x => x.Token).IsUnique();
            e.HasIndex(x => x.IdWorkspace);
            e.HasIndex(x => x.IdUsuario);
            e.HasIndex(x => x.TipoAcao);
            e.HasIndex(x => x.IsUsado);
            e.HasIndex(x => x.DataExpiracao);
        });

    }
}
