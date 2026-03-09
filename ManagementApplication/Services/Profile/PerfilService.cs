using ManagementDomain.Entities.Profile;
using ManagementInfrastructure.Repositories;
using MicroserviceCore.Respostas;
using MicroserviceCore.Services;

namespace ManagementApplication.Services.Profile;

/// <summary>
/// Interface para serviços relacionados a perfis
/// </summary>
public interface IPerfilService
{
    /// <summary>
    /// Cria um novo perfil customizado em um workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="titulo">Título do perfil</param>
    /// <param name="descricao">Descrição do perfil</param>
    /// <param name="cor">Cor em hexadecimal (ex: #FF5733)</param>
    /// <param name="posicao">Posição na hierarquia (maior = mais poder)</param>
    /// <param name="destacavel">Se o perfil pode ser destacado visualmente</param>
    Task<RespostaProcessamento> CriarPerfilAsync(Guid idWorkspace, string titulo, string? descricao, string? cor, int posicao, bool destacavel);

    /// <summary>
    /// Edita um perfil existente
    /// </summary>
    /// <param name="idPerfil">ID do perfil</param>
    /// <param name="titulo">Novo título</param>
    /// <param name="descricao">Nova descrição</param>
    /// <param name="cor">Nova cor</param>
    /// <param name="posicao">Nova posição</param>
    /// <param name="destacavel">Se pode ser destacado</param>
    Task<RespostaProcessamento> EditarPerfilAsync(Guid idPerfil, string titulo, string? descricao, string? cor, int posicao, bool destacavel);

    /// <summary>
    /// Remove um perfil do workspace
    /// </summary>
    /// <param name="idPerfil">ID do perfil</param>
    Task<RespostaProcessamento> RemoverPerfilAsync(Guid idPerfil);

    /// <summary>
    /// Lista todos os perfis de um workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    Task<RespostaProcessamento> ListarPerfisDoWorkspaceAsync(Guid idWorkspace);

    /// <summary>
    /// Obtém um perfil com suas permissões
    /// </summary>
    /// <param name="idPerfil">ID do perfil</param>
    Task<RespostaProcessamento> ObterPerfilComPermissoesAsync(Guid idPerfil);

    /// <summary>
    /// Atribui permissões a um perfil
    /// </summary>
    /// <param name="idPerfil">ID do perfil</param>
    /// <param name="idsPermissoes">Lista de IDs de permissões</param>
    Task<RespostaProcessamento> AtribuirPermissoesAsync(Guid idPerfil, List<Guid> idsPermissoes);

    /// <summary>
    /// Remove permissões de um perfil
    /// </summary>
    /// <param name="idPerfil">ID do perfil</param>
    /// <param name="idsPermissoes">Lista de IDs de permissões a remover</param>
    Task<RespostaProcessamento> RemoverPermissoesAsync(Guid idPerfil, List<Guid> idsPermissoes);

    /// <summary>
    /// Reordena a hierarquia de perfis de um workspace
    /// </summary>
    /// <param name="idWorkspace">ID do workspace</param>
    /// <param name="ordenacao">Dicionário com IdPerfil e nova posição</param>
    Task<RespostaProcessamento> ReordenarPerfisAsync(Guid idWorkspace, Dictionary<Guid, int> ordenacao);
}

/// <summary>
/// Service para gerenciamento de perfis
/// </summary>
public class PerfilService(IManagementUnitOfWork uow) : BaseContextService, IPerfilService
{
    private readonly IManagementUnitOfWork _uow = uow;

    /// <summary>
    /// Cria um novo perfil customizado em um workspace
    /// </summary>
    public async Task<RespostaProcessamento> CriarPerfilAsync(
        Guid idWorkspace, 
        string titulo, 
        string? descricao, 
        string? cor, 
        int posicao, 
        bool destacavel)
    {
        // 1. Validações básicas
        if (string.IsNullOrWhiteSpace(titulo))
        {
            AddErroProcessamento("Título do perfil é obrigatório.");
            return RetornaProcessamento();
        }

        if (posicao < 0)
        {
            AddErroProcessamento("Posição deve ser maior ou igual a zero.");
            return RetornaProcessamento();
        }

        // 2. Validar se workspace existe
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Validar se já existe perfil com mesmo título no workspace
        var tituloExiste = await _uow.Perfis.TituloJaExisteNoWorkspace(titulo, idWorkspace);
        if (tituloExiste)
        {
            AddErroProcessamento($"Já existe um perfil com o título '{titulo}' neste workspace.");
            return RetornaProcessamento();
        }

        // 4. Validar cor (se fornecida)
        if (!string.IsNullOrWhiteSpace(cor) && !ValidarCorHex(cor))
        {
            AddErroProcessamento("Cor deve estar no formato hexadecimal (ex: #FF5733).");
            return RetornaProcessamento();
        }

        // 5. Criar perfil
        var perfil = new Perfil
        {
            IdPerfil = Guid.NewGuid(),
            IdWorkspace = idWorkspace,
            TituloPerfil = titulo,
            Descricao = descricao,
            Cor = cor,
            Posicao = posicao,
            Destacavel = destacavel
        };
        _uow.Perfis.Adicionar(perfil);

        // 6. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao criar perfil. Tente novamente.");
            return RetornaProcessamento();
        }

        // 7. Retornar dados do perfil criado
        var resultado = new
        {
            perfil.IdPerfil,
            Titulo = perfil.TituloPerfil,
            perfil.Descricao,
            perfil.Cor,
            perfil.Posicao,
            perfil.Destacavel,
            Workspace = new
            {
                workspace.IdWorkspace,
                Nome = workspace.NomeWorkspace
            }
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Edita um perfil existente
    /// </summary>
    public async Task<RespostaProcessamento> EditarPerfilAsync(
        Guid idPerfil,
        string titulo,
        string? descricao,
        string? cor,
        int posicao,
        bool destacavel)
    {
        // 1. Validações básicas
        if (string.IsNullOrWhiteSpace(titulo))
        {
            AddErroProcessamento("Título do perfil é obrigatório.");
            return RetornaProcessamento();
        }

        if (posicao < 0)
        {
            AddErroProcessamento("Posição deve ser maior ou igual a zero.");
            return RetornaProcessamento();
        }

        // 2. Buscar perfil
        var perfil = await _uow.Perfis.ObterPorId(idPerfil);
        if (perfil == null)
        {
            AddErroProcessamento("Perfil não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Validar se título já existe (exceto para o próprio perfil)
        var tituloExiste = await _uow.Perfis.TituloJaExisteNoWorkspace(titulo, perfil.IdWorkspace, idPerfil);
        if (tituloExiste)
        {
            AddErroProcessamento($"Já existe outro perfil com o título '{titulo}' neste workspace.");
            return RetornaProcessamento();
        }

        // 4. Validar cor (se fornecida)
        if (!string.IsNullOrWhiteSpace(cor) && !ValidarCorHex(cor))
        {
            AddErroProcessamento("Cor deve estar no formato hexadecimal (ex: #FF5733).");
            return RetornaProcessamento();
        }

        // 5. Atualizar perfil
        perfil.TituloPerfil = titulo;
        perfil.Descricao = descricao;
        perfil.Cor = cor;
        perfil.Posicao = posicao;
        perfil.Destacavel = destacavel;
        _uow.Perfis.Atualizar(perfil);

        // 6. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao editar perfil. Tente novamente.");
            return RetornaProcessamento();
        }

        // 7. Retornar dados atualizados
        var resultado = new
        {
            perfil.IdPerfil,
            Titulo = perfil.TituloPerfil,
            perfil.Descricao,
            perfil.Cor,
            perfil.Posicao,
            perfil.Destacavel
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Remove um perfil do workspace
    /// </summary>
    public async Task<RespostaProcessamento> RemoverPerfilAsync(Guid idPerfil)
    {
        // 1. Buscar perfil
        var perfil = await _uow.Perfis.ObterPorId(idPerfil);
        if (perfil == null)
        {
            AddErroProcessamento("Perfil não encontrado.");
            return RetornaProcessamento();
        }

        // 2. Verificar se há usuários com este perfil
        var perfilComDetalhes = await _uow.Perfis.ObterComPermissoes(idPerfil);
        if (perfilComDetalhes?.Usuarios?.Any() == true)
        {
            AddErroProcessamento("Não é possível remover um perfil que está atribuído a usuários.");
            return RetornaProcessamento();
        }

        // 3. Remover perfil
        _uow.Perfis.Remover(perfil);

        // 4. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao remover perfil. Tente novamente.");
            return RetornaProcessamento();
        }

        // 5. Retornar confirmação
        var resultado = new
        {
            Mensagem = "Perfil removido com sucesso.",
            IdPerfil = idPerfil,
            Titulo = perfil.TituloPerfil
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Lista todos os perfis de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> ListarPerfisDoWorkspaceAsync(Guid idWorkspace)
    {
        // 1. Validar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 2. Buscar perfis
        var perfis = await _uow.Perfis.ObterPerfisDoWorkspace(idWorkspace);

        // 3. Mapear para DTO
        var resultado = perfis.Select(p => new
        {
            p.IdPerfil,
            Titulo = p.TituloPerfil,
            p.Descricao,
            p.Cor,
            p.Posicao,
            p.Destacavel
        }).ToList();

        AdicionaRetorno(new
        {
            Workspace = new
            {
                workspace.IdWorkspace,
                Nome = workspace.NomeWorkspace
            },
            TotalPerfis = resultado.Count,
            Perfis = resultado
        });

        return RetornaProcessamento();
    }

    /// <summary>
    /// Obtém um perfil com suas permissões
    /// </summary>
    public async Task<RespostaProcessamento> ObterPerfilComPermissoesAsync(Guid idPerfil)
    {
        // 1. Buscar perfil com permissões
        var perfil = await _uow.Perfis.ObterComPermissoes(idPerfil);
        if (perfil == null)
        {
            AddErroProcessamento("Perfil não encontrado.");
            return RetornaProcessamento();
        }

        // 2. Mapear para DTO
        var resultado = new
        {
            perfil.IdPerfil,
            Titulo = perfil.TituloPerfil,
            perfil.Descricao,
            perfil.Cor,
            perfil.Posicao,
            perfil.Destacavel,
            Permissoes = perfil.PerfilPermissao?.Select(pp => new
            {
                pp.Permissao.IdPermissao,
                Nome = pp.Permissao.NomePermissao,
                pp.Permissao.Descricao
            }).ToList() ?? []
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Atribui permissões a um perfil
    /// </summary>
    public async Task<RespostaProcessamento> AtribuirPermissoesAsync(Guid idPerfil, List<Guid> idsPermissoes)
    {
        // 1. Validações básicas
        if (idsPermissoes == null || idsPermissoes.Count == 0)
        {
            AddErroProcessamento("É necessário informar ao menos uma permissão.");
            return RetornaProcessamento();
        }

        // 2. Buscar perfil com permissões atuais
        var perfil = await _uow.Perfis.ObterComPermissoes(idPerfil);
        if (perfil == null)
        {
            AddErroProcessamento("Perfil não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Validar se todas as permissões existem
        var permissoesExistentes = new List<Permissao>();
        foreach (var idPermissao in idsPermissoes)
        {
            var permissao = await _uow.Permissoes.ObterPorId(idPermissao);
            if (permissao == null)
            {
                AddErroProcessamento($"Permissão com ID {idPermissao} não encontrada.");
                return RetornaProcessamento();
            }
            permissoesExistentes.Add(permissao);
        }

        // 4. Verificar quais permissões já estão atribuídas
        var permissoesAtuais = perfil.PerfilPermissao?.Select(pp => pp.IdPermissao).ToList() ?? new List<Guid>();
        var novasPermissoes = idsPermissoes.Except(permissoesAtuais).ToList();

        if (novasPermissoes.Count == 0)
        {
            AddErroProcessamento("Todas as permissões informadas já estão atribuídas a este perfil.");
            return RetornaProcessamento();
        }

        // 5. Adicionar novas permissões
        foreach (var idPermissao in novasPermissoes)
        {
            var perfilPermissao = new PerfilPermissao
            {
                IdPerfil = idPerfil,
                IdPermissao = idPermissao
            };
            
            // Adicionar à coleção do perfil (EF Core vai rastrear)
            perfil.PerfilPermissao ??= new List<PerfilPermissao>();
            perfil.PerfilPermissao.Add(perfilPermissao);
        }

        _uow.Perfis.Atualizar(perfil);

        // 6. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao atribuir permissões. Tente novamente.");
            return RetornaProcessamento();
        }

        // 7. Retornar resultado
        var resultado = new
        {
            perfil.IdPerfil,
            Titulo = perfil.TituloPerfil,
            PermissoesAdicionadas = novasPermissoes.Count,
            TotalPermissoes = perfil.PerfilPermissao?.Count ?? 0
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Remove permissões de um perfil
    /// </summary>
    public async Task<RespostaProcessamento> RemoverPermissoesAsync(Guid idPerfil, List<Guid> idsPermissoes)
    {
        // 1. Validações básicas
        if (idsPermissoes == null || idsPermissoes.Count == 0)
        {
            AddErroProcessamento("É necessário informar ao menos uma permissão.");
            return RetornaProcessamento();
        }

        // 2. Buscar perfil com permissões
        var perfil = await _uow.Perfis.ObterComPermissoes(idPerfil);
        if (perfil == null)
        {
            AddErroProcessamento("Perfil não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Verificar quais permissões estão atribuídas
        var permissoesParaRemover = perfil.PerfilPermissao?
            .Where(pp => idsPermissoes.Contains(pp.IdPermissao))
            .ToList();

        if (permissoesParaRemover == null || permissoesParaRemover.Count == 0)
        {
            AddErroProcessamento("Nenhuma das permissões informadas está atribuída a este perfil.");
            return RetornaProcessamento();
        }

        // 4. Remover permissões
        foreach (var perfilPermissao in permissoesParaRemover)
        {
            perfil.PerfilPermissao?.Remove(perfilPermissao);
        }

        _uow.Perfis.Atualizar(perfil);

        // 5. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao remover permissões. Tente novamente.");
            return RetornaProcessamento();
        }

        // 6. Retornar resultado
        var resultado = new
        {
            perfil.IdPerfil,
            Titulo = perfil.TituloPerfil,
            PermissoesRemovidas = permissoesParaRemover.Count,
            TotalPermissoes = perfil.PerfilPermissao?.Count ?? 0
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Reordena a hierarquia de perfis de um workspace
    /// </summary>
    public async Task<RespostaProcessamento> ReordenarPerfisAsync(Guid idWorkspace, Dictionary<Guid, int> ordenacao)
    {
        // 1. Validações básicas
        if (ordenacao == null || ordenacao.Count == 0)
        {
            AddErroProcessamento("É necessário informar a nova ordenação dos perfis.");
            return RetornaProcessamento();
        }

        // 2. Validar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Buscar todos os perfis do workspace
        var perfis = await _uow.Perfis.ObterPerfisDoWorkspace(idWorkspace);

        // 4. Validar se todos os perfis pertencem ao workspace
        var idsPerfisWorkspace = perfis.Select(p => p.IdPerfil).ToList();
        var idsPerfisOrdenacao = ordenacao.Keys.ToList();
        var perfisInvalidos = idsPerfisOrdenacao.Except(idsPerfisWorkspace).ToList();

        if (perfisInvalidos.Any())
        {
            AddErroProcessamento("Um ou mais perfis não pertencem a este workspace.");
            return RetornaProcessamento();
        }

        // 5. Atualizar posições
        var perfisAtualizados = 0;
        foreach (var (idPerfil, novaPosicao) in ordenacao)
        {
            var perfil = perfis.FirstOrDefault(p => p.IdPerfil == idPerfil);
            if (perfil != null && perfil.Posicao != novaPosicao)
            {
                perfil.Posicao = novaPosicao;
                _uow.Perfis.Atualizar(perfil);
                perfisAtualizados++;
            }
        }

        // 6. Commit
        if (perfisAtualizados > 0)
        {
            var sucesso = await _uow.CommitAsync();
            if (!sucesso)
            {
                AddErroProcessamento("Erro ao reordenar perfis. Tente novamente.");
                return RetornaProcessamento();
            }
        }

        // 7. Retornar resultado
        var resultado = new
        {
            Workspace = new
            {
                workspace.IdWorkspace,
                Nome = workspace.NomeWorkspace
            },
            PerfisAtualizados = perfisAtualizados,
            NovaOrdem = perfis.OrderByDescending(p => p.Posicao).Select(p => new
            {
                p.IdPerfil,
                Titulo = p.TituloPerfil,
                p.Posicao
            }).ToList()
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    #region Métodos Privados

    /// <summary>
    /// Valida se a cor está no formato hexadecimal correto
    /// </summary>
    private static bool ValidarCorHex(string cor)
    {
        if (string.IsNullOrWhiteSpace(cor))
            return false;

        // Deve começar com # e ter 7 caracteres (#RRGGBB) ou 4 caracteres (#RGB)
        if (!cor.StartsWith("#"))
            return false;

        if (cor.Length != 7 && cor.Length != 4)
            return false;

        // Verificar se todos os caracteres após # são hexadecimais
        var hex = cor[1..];
        return hex.All(c => "0123456789ABCDEFabcdef".Contains(c));
    }

    #endregion
}

