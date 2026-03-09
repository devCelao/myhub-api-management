using DomainObjects.Enums;
using ManagementInfrastructure.Repositories;
using MicroserviceCore.Respostas;
using MicroserviceCore.Services;

namespace ManagementApplication.Services.Organization;

/// <summary>
/// Interface para serviços relacionados à gestão de workspaces
/// </summary>
public interface IGestaoWorkspaceService
{
    /// <summary>
    /// Edita as informações básicas de um workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="novoNome">Novo nome do workspace</param>
    /// <param name="novoDominio">Novo domínio customizado (opcional)</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> EditarWorkspaceAsync(Guid idWorkspace, string novoNome, string? novoDominio, Guid idUsuarioSolicitante);

    /// <summary>
    /// Desativa um workspace (soft delete)
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> DesativarWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante);

    /// <summary>
    /// Reativa um workspace desativado
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> ReativarWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante);

    /// <summary>
    /// Altera o plano de assinatura do workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="novoPlano">Novo tipo de plano</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> AlterarPlanoAsync(Guid idWorkspace, TipoPlano novoPlano, Guid idUsuarioSolicitante);

    /// <summary>
    /// Obtém informações detalhadas de um workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> ObterDetalhesWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante);

    /// <summary>
    /// Lista todos os workspaces de um usuário
    /// </summary>
    /// <param name="idUsuario">ID do usuário</param>
    Task<RespostaProcessamento> ListarWorkspacesDoUsuarioAsync(Guid idUsuario);

    /// <summary>
    /// Obtém estatísticas do workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> ObterEstatisticasWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante);

    /// <summary>
    /// Obtém hierarquia do workspace (matriz e filiais)
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="idUsuarioSolicitante">ID do usuário que está fazendo a solicitação (deve ser admin)</param>
    Task<RespostaProcessamento> ObterHierarquiaWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante);
}

/// <summary>
/// Service para gerenciamento de workspaces
/// </summary>
public class GestaoWorkspaceService(IManagementUnitOfWork uow) : BaseContextService, IGestaoWorkspaceService
{
    private readonly IManagementUnitOfWork _uow = uow;

    /// <summary>
    /// Edita as informações básicas de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> EditarWorkspaceAsync(
        Guid idWorkspace,
        string novoNome,
        string? novoDominio,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem editar o workspace.");
            return RetornaProcessamento();
        }

        // 2. Buscar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Validar novo nome
        if (string.IsNullOrWhiteSpace(novoNome))
        {
            AddErroProcessamento("Nome do workspace é obrigatório.");
            return RetornaProcessamento();
        }

        // 4. Verificar se novo nome já existe (se mudou)
        if (workspace.NomeWorkspace != novoNome)
        {
            var nomeExiste = await _uow.Workspaces.ExisteWorkspaceComNome(novoNome);
            if (nomeExiste)
            {
                AddErroProcessamento("Já existe um workspace com este nome.");
                return RetornaProcessamento();
            }

            // Atualizar nome e slug
            workspace.NomeWorkspace = novoNome;
            workspace.Slug = GerarSlug(novoNome);
        }

        // 5. Atualizar domínio (se fornecido)
        if (novoDominio != null)
        {
            workspace.Dominio = string.IsNullOrWhiteSpace(novoDominio) ? null : novoDominio.Trim().ToLower();
        }

        _uow.Workspaces.Atualizar(workspace);

        // 6. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao editar workspace. Tente novamente.");
            return RetornaProcessamento();
        }

        // 7. Retornar resultado
        var resultado = new
        {
            Mensagem = "Workspace editado com sucesso.",
            workspace.IdWorkspace,
            Nome = workspace.NomeWorkspace,
            workspace.Slug,
            workspace.Dominio
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Desativa um workspace (soft delete)
    /// </summary>
    public async Task<RespostaProcessamento> DesativarWorkspaceAsync(
        Guid idWorkspace,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem desativar o workspace.");
            return RetornaProcessamento();
        }

        // 2. Buscar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Verificar se já está desativado
        if (!workspace.IndAtivo)
        {
            AddErroProcessamento("Este workspace já está desativado.");
            return RetornaProcessamento();
        }

        // 4. Desativar workspace
        workspace.IndAtivo = false;
        _uow.Workspaces.Atualizar(workspace);

        // 5. Desativar assinatura se existir
        var assinatura = await _uow.Assinaturas.ObterPorWorkspace(idWorkspace);
        if (assinatura != null)
        {
            assinatura.Desativar();
            _uow.Assinaturas.Atualizar(assinatura);
        }

        // 6. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao desativar workspace. Tente novamente.");
            return RetornaProcessamento();
        }

        // 7. Retornar resultado
        var resultado = new
        {
            Mensagem = "Workspace desativado com sucesso.",
            workspace.IdWorkspace,
            Nome = workspace.NomeWorkspace
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Reativa um workspace desativado
    /// </summary>
    public async Task<RespostaProcessamento> ReativarWorkspaceAsync(
        Guid idWorkspace,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem reativar o workspace.");
            return RetornaProcessamento();
        }

        // 2. Buscar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Verificar se está desativado
        if (workspace.IndAtivo)
        {
            AddErroProcessamento("Este workspace já está ativo.");
            return RetornaProcessamento();
        }

        // 4. Reativar workspace
        workspace.IndAtivo = true;
        _uow.Workspaces.Atualizar(workspace);

        // 5. Reativar assinatura se existir
        var assinatura = await _uow.Assinaturas.ObterPorWorkspace(idWorkspace);
        if (assinatura != null)
        {
            assinatura.Ativar();
            _uow.Assinaturas.Atualizar(assinatura);
        }

        // 6. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao reativar workspace. Tente novamente.");
            return RetornaProcessamento();
        }

        // 7. Retornar resultado
        var resultado = new
        {
            Mensagem = "Workspace reativado com sucesso.",
            workspace.IdWorkspace,
            Nome = workspace.NomeWorkspace
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Altera o plano de assinatura do workspace
    /// </summary>
    public async Task<RespostaProcessamento> AlterarPlanoAsync(
        Guid idWorkspace,
        TipoPlano novoPlano,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem alterar o plano do workspace.");
            return RetornaProcessamento();
        }

        // 2. Buscar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Verificar se o plano é diferente
        if (workspace.Plano == novoPlano)
        {
            AddErroProcessamento("O workspace já está neste plano.");
            return RetornaProcessamento();
        }

        // 4. Atualizar plano do workspace
        var planoAnterior = workspace.Plano;
        workspace.Plano = novoPlano;
        _uow.Workspaces.Atualizar(workspace);

        // 5. Atualizar assinatura
        var assinatura = await _uow.Assinaturas.ObterPorWorkspace(idWorkspace);
        if (assinatura != null)
        {
            assinatura.AlterarPlano(novoPlano.ToString());
            _uow.Assinaturas.Atualizar(assinatura);
        }

        // 6. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao alterar plano. Tente novamente.");
            return RetornaProcessamento();
        }

        // 7. Retornar resultado
        var resultado = new
        {
            Mensagem = "Plano alterado com sucesso.",
            workspace.IdWorkspace,
            Nome = workspace.NomeWorkspace,
            PlanoAnterior = planoAnterior.ToString(),
            PlanoAtual = novoPlano.ToString()
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Obtém informações detalhadas de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> ObterDetalhesWorkspaceAsync(
        Guid idWorkspace,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem visualizar detalhes do workspace.");
            return RetornaProcessamento();
        }

        // 2. Buscar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Buscar assinatura
        var assinatura = await _uow.Assinaturas.ObterPorWorkspace(idWorkspace);

        // 4. Buscar estatísticas básicas
        var vinculos = await _uow.UsuariosWorkspace.ObterVinculosAtivosDoWorkspace(idWorkspace);
        var perfis = await _uow.Perfis.ObterPerfisDoWorkspace(idWorkspace);
        var convitesPendentes = await _uow.Convites.ObterConvitesPendentesDoWorkspace(idWorkspace);

        // 5. Montar resultado
        var resultado = new
        {
            workspace.IdWorkspace,
            Nome = workspace.NomeWorkspace,
            workspace.Slug,
            workspace.Dominio,
            Plano = workspace.Plano.ToString(),
            workspace.IndAtivo,
            workspace.DataCriacao,
            Assinatura = assinatura != null ? new
            {
                assinatura.IdAssinatura,
                assinatura.CodPlano,
                assinatura.DataInicio,
                assinatura.DataFim,
                assinatura.IndAssinaturaAtiva
            } : null,
            Estatisticas = new
            {
                TotalUsuarios = vinculos.Count,
                TotalAdmins = vinculos.Count(v => v.IndAdmin),
                TotalPerfis = perfis.Count,
                TotalConvitesPendentes = convitesPendentes.Count
            }
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Lista todos os workspaces de um usuário
    /// </summary>
    public async Task<RespostaProcessamento> ListarWorkspacesDoUsuarioAsync(Guid idUsuario)
    {
        // 1. Validar se usuário existe
        var usuario = await _uow.Usuarios.ObterPorId(idUsuario);
        if (usuario == null)
        {
            AddErroProcessamento("Usuário não encontrado.");
            return RetornaProcessamento();
        }

        // 2. Buscar workspaces do usuário
        var vinculos = await _uow.UsuariosWorkspace.ObterVinculosDoUsuario(idUsuario);

        // 3. Mapear para DTO
        var workspaces = new List<object>();
        foreach (var vinculo in vinculos)
        {
            var workspace = await _uow.Workspaces.ObterPorId(vinculo.IdWorkspace);
            if (workspace != null)
            {
                workspaces.Add(new
                {
                    workspace.IdWorkspace,
                    Nome = workspace.NomeWorkspace,
                    workspace.Slug,
                    Plano = workspace.Plano.ToString(),
                    workspace.IndAtivo,
                    vinculo.IndAdmin,
                    vinculo.IndPadrao,
                    EhProprietario = vinculo.IndPadrao && vinculo.IndAdmin,
                    workspace.DataCriacao
                });
            }
        }

        // 4. Retornar resultado
        var resultado = new
        {
            IdUsuario = idUsuario,
            usuario.NomeUsuario,
            TotalWorkspaces = workspaces.Count,
            Workspaces = workspaces
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Obtém estatísticas do workspace
    /// </summary>
    public async Task<RespostaProcessamento> ObterEstatisticasWorkspaceAsync(
        Guid idWorkspace,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem visualizar estatísticas do workspace.");
            return RetornaProcessamento();
        }

        // 2. Buscar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Buscar dados para estatísticas
        var vinculos = await _uow.UsuariosWorkspace.ObterVinculosAtivosDoWorkspace(idWorkspace);
        var perfis = await _uow.Perfis.ObterPerfisDoWorkspace(idWorkspace);
        var convitesPendentes = await _uow.Convites.ObterConvitesPendentesDoWorkspace(idWorkspace);

        // 4. Calcular estatísticas
        var totalUsuarios = vinculos.Count;
        var totalAdmins = vinculos.Count(v => v.IndAdmin);
        var totalUsuariosComuns = totalUsuarios - totalAdmins;
        var totalPerfis = perfis.Count;
        var totalConvitesPendentes = convitesPendentes.Count;

        // Usuários por status
        var usuariosPorStatus = vinculos
            .GroupBy(v => v.StatusVinculo)
            .Select(g => new
            {
                Status = g.Key.ToString(),
                Total = g.Count()
            })
            .ToList();

        // Distribuição de perfis
        var distribuicaoPerfis = new List<object>();
        foreach (var perfil in perfis)
        {
            var usuariosComPerfil = vinculos
                .Count(v => v.Perfis != null && v.Perfis.Any(p => p.IdPerfil == perfil.IdPerfil));
            
            distribuicaoPerfis.Add(new
            {
                perfil.IdPerfil,
                Titulo = perfil.TituloPerfil,
                TotalUsuarios = usuariosComPerfil
            });
        }

        // 5. Montar resultado
        var resultado = new
        {
            workspace.IdWorkspace,
            Nome = workspace.NomeWorkspace,
            Plano = workspace.Plano.ToString(),
            workspace.DataCriacao,
            Usuarios = new
            {
                Total = totalUsuarios,
                Admins = totalAdmins,
                UsuariosComuns = totalUsuariosComuns,
                PorStatus = usuariosPorStatus
            },
            Perfis = new
            {
                Total = totalPerfis,
                Distribuicao = distribuicaoPerfis
            },
            Convites = new
            {
                Pendentes = totalConvitesPendentes
            }
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Obtém hierarquia do workspace (matriz e filiais)
    /// </summary>
    public async Task<RespostaProcessamento> ObterHierarquiaWorkspaceAsync(
        Guid idWorkspace,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem visualizar a hierarquia do workspace.");
            return RetornaProcessamento();
        }

        // 2. Buscar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Buscar hierarquia completa
        var (matriz, filiais) = await _uow.Workspaces.ObterHierarquiaCompleta(idWorkspace, incluirInativos: false);

        // 4. Montar resultado
        var resultado = new
        {
            WorkspaceAtual = new
            {
                workspace.IdWorkspace,
                Nome = workspace.NomeWorkspace,
                workspace.Slug,
                workspace.LimiteFiliais,
                EhMatriz = workspace.IdWorkspacePai == null,
                EhFilial = workspace.IdWorkspacePai != null
            },
            Matriz = matriz != null ? new
            {
                matriz.IdWorkspace,
                Nome = matriz.NomeWorkspace,
                matriz.Slug,
                matriz.LimiteFiliais,
                QuantidadeFiliais = filiais.Count
            } : null,
            Filiais = filiais.Select(f => new
            {
                f.IdWorkspace,
                Nome = f.NomeWorkspace,
                f.Slug,
                f.IndAtivo,
                f.DataCriacao
            }).ToList(),
            Estatisticas = new
            {
                TotalFiliais = filiais.Count,
                FiliaisAtivas = filiais.Count(f => f.IndAtivo),
                FiliaisInativas = filiais.Count(f => !f.IndAtivo),
                PodeAdicionarFiliais = matriz != null && matriz.LimiteFiliais > filiais.Count
            }
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    #region Métodos Privados

    /// <summary>
    /// Gera um slug a partir do nome do workspace
    /// </summary>
    private static string GerarSlug(string nome)
    {
        var slug = nome.ToLower()
            .Trim()
            .Replace(" ", "-")
            .Replace("_", "-");

        // Remove caracteres especiais
        slug = new string(slug.Where(c => char.IsLetterOrDigit(c) || c == '-').ToArray());

        // Remove hífens duplicados
        while (slug.Contains("--"))
        {
            slug = slug.Replace("--", "-");
        }

        return slug.Trim('-');
    }

    #endregion
}

