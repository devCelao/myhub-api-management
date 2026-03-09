using ManagementDomain.Entities.Organization;
using ManagementInfrastructure.Repositories;
using System.Text;
using System.Text.Json;
using DomainObjects.Enums;
using MicroserviceCore.Respostas;
using MicroserviceCore.Services;

namespace ManagementApplication.Services.Organization;

/// <summary>
/// Interface para serviços relacionados à hierarquia de workspaces (matriz e filiais)
/// </summary>
public interface IHierarquiaWorkspaceService
{
    /// <summary>
    /// Cria um workspace filial vinculado a uma matriz
    /// </summary>
    Task<RespostaProcessamento> CriarFilialAsync(Guid idWorkspaceMatriz, string nomeFilial, string? dominio, int limiteFiliais, Guid idUsuarioSolicitante);
    
    /// <summary>
    /// Valida se um workspace pode criar uma filial
    /// </summary>
    Task<RespostaProcessamento> ValidarCriacaoFilialAsync(Guid idWorkspaceMatriz, Guid idUsuarioSolicitante);
    
    /// <summary>
    /// Lista a hierarquia completa de um workspace (matriz e filiais)
    /// </summary>
    Task<RespostaProcessamento> ListarHierarquiaAsync(Guid idWorkspace, bool incluirInativos, Guid idUsuarioSolicitante);
    
    /// <summary>
    /// Transfere uma filial para outra matriz
    /// </summary>
    Task<RespostaProcessamento> TransferirFilialAsync(Guid idWorkspaceFilial, Guid idNovaMatriz, Guid idUsuarioSolicitante);
    
    /// <summary>
    /// Transforma uma matriz em filial de outra matriz
    /// </summary>
    Task<RespostaProcessamento> TransferirMatrizParaFilialAsync(Guid idWorkspaceMatriz, Guid idNovaMatriz, Guid idUsuarioSolicitante);
    
    /// <summary>
    /// Exclui um workspace (matriz ou filial)
    /// </summary>
    Task<RespostaProcessamento> ExcluirWorkspaceAsync(Guid idWorkspace, Guid idUsuarioSolicitante);
    
    /// <summary>
    /// Desvincula filiais de uma matriz, transformando-as em matrizes independentes
    /// </summary>
    Task<RespostaProcessamento> DesvincularFiliaisAsync(Guid idWorkspaceMatriz, List<Guid> idsFiliais, Guid idUsuarioSolicitante);
    
    /// <summary>
    /// Confirma uma ação que requer token de confirmação
    /// </summary>
    Task<RespostaProcessamento> ConfirmarAcaoAsync(string token, Guid idUsuario);
    
    /// <summary>
    /// Atualiza o limite de filiais de um workspace matriz
    /// </summary>
    Task<RespostaProcessamento> AtualizarLimiteFiliaisAsync(Guid idWorkspace, int novoLimite, Guid idUsuarioSolicitante);
}

/// <summary>
/// Service para gerenciamento de hierarquia de workspaces (matriz e filiais)
/// </summary>
public class HierarquiaWorkspaceService(IManagementUnitOfWork uow) : BaseContextService, IHierarquiaWorkspaceService
{
    private readonly IManagementUnitOfWork _uow = uow;
    private const int TOKEN_EXPIRACAO_HORAS = 24;

    // ============================================
    // CRIAÇÃO DE FILIAL
    // ============================================

    /// <summary>
    /// Cria um workspace filial vinculado a uma matriz
    /// </summary>
    public async Task<RespostaProcessamento> CriarFilialAsync(
        Guid idWorkspaceMatriz,
        string nomeFilial,
        string? dominio,
        int limiteFiliais,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace matriz
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspaceMatriz);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem criar filiais.");
            return RetornaProcessamento();
        }

        // 2. Validar workspace matriz
        var matriz = await _uow.Workspaces.ObterPorId(idWorkspaceMatriz);
        if (matriz == null)
        {
            AddErroProcessamento("Workspace matriz não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Validar se é uma matriz (não pode ser filial criando filial)
        if (matriz.IdWorkspacePai != null)
        {
            AddErroProcessamento("Apenas workspaces matriz podem criar filiais. Este workspace é uma filial.");
            return RetornaProcessamento();
        }

        // 4. Validar limite de filiais
        if (matriz.LimiteFiliais == 0)
        {
            AddErroProcessamento("Este workspace não tem permissão para criar filiais.");
            return RetornaProcessamento();
        }

        var filiaisAtivas = await _uow.Workspaces.ContarFiliaisAtivas(idWorkspaceMatriz);
        if (filiaisAtivas >= matriz.LimiteFiliais)
        {
            AddErroProcessamento($"Limite de filiais atingido. Máximo permitido: {matriz.LimiteFiliais}, atual: {filiaisAtivas}.");
            return RetornaProcessamento();
        }

        // 5. Validar nome único
        if (string.IsNullOrWhiteSpace(nomeFilial))
        {
            AddErroProcessamento("Nome da filial é obrigatório.");
            return RetornaProcessamento();
        }

        if (await _uow.Workspaces.ExisteWorkspaceComNome(nomeFilial))
        {
            AddErroProcessamento("Já existe um workspace com este nome.");
            return RetornaProcessamento();
        }

        // 6. Gerar slug único
        var slug = GerarSlug(nomeFilial);
        var slugFinal = slug;
        var contador = 1;
        while (await _uow.Workspaces.SlugJaExiste(slugFinal))
        {
            slugFinal = $"{slug}-{contador}";
            contador++;
        }

        // 7. Criar workspace filial
        var filial = new Workspace
        {
            IdWorkspace = Guid.NewGuid(),
            IdWorkspacePai = idWorkspaceMatriz,
            NomeWorkspace = nomeFilial,
            Slug = slugFinal,
            Dominio = dominio,
            Plano = matriz.Plano, // Herda o plano da matriz
            LimiteFiliais = limiteFiliais,
            IndAtivo = true,
            DataCriacao = DateTime.UtcNow
        };

        _uow.Workspaces.Adicionar(filial);

        // 8. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao criar filial. Tente novamente.");
            return RetornaProcessamento();
        }

        // 9. Retornar resultado
        var quantidadeFiliais = await _uow.Workspaces.ContarFiliaisAtivas(filial.IdWorkspace);
        var resultado = new
        {
            Mensagem = "Filial criada com sucesso.",
            IdWorkspaceFilial = filial.IdWorkspace,
            Slug = filial.Slug,
            Workspace = new
            {
                filial.IdWorkspace,
                filial.IdWorkspacePai,
                NomeWorkspace = filial.NomeWorkspace,
                filial.Slug,
                filial.Dominio,
                Plano = filial.Plano.ToString(),
                filial.LimiteFiliais,
                QuantidadeFiliais = quantidadeFiliais,
                filial.IndAtivo,
                filial.DataCriacao
            }
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Valida se um workspace pode criar uma filial
    /// </summary>
    public async Task<RespostaProcessamento> ValidarCriacaoFilialAsync(
        Guid idWorkspaceMatriz,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspaceMatriz);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem validar criação de filiais.");
            return RetornaProcessamento();
        }

        // 2. Buscar workspace matriz
        var matriz = await _uow.Workspaces.ObterPorId(idWorkspaceMatriz);
        if (matriz == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Validar se é uma matriz
        if (matriz.IdWorkspacePai != null)
        {
            var resultado = new
            {
                PodeCriar = false,
                Mensagem = "Este workspace é uma filial e não pode criar outras filiais.",
                LimiteFiliais = 0,
                FiliaisAtuais = 0,
                FiliaisDisponiveis = 0
            };
            AdicionaRetorno(resultado);
            return RetornaProcessamento();
        }

        // 4. Calcular disponibilidade
        var filiaisAtivas = await _uow.Workspaces.ContarFiliaisAtivas(idWorkspaceMatriz);
        var disponiveis = matriz.LimiteFiliais - filiaisAtivas;
        var podeCriar = matriz.LimiteFiliais > 0 && disponiveis > 0;

        var resultadoFinal = new
        {
            PodeCriar = podeCriar,
            Mensagem = podeCriar 
                ? $"Pode criar {disponiveis} filial(is)." 
                : matriz.LimiteFiliais == 0 
                    ? "Sem permissão para criar filiais." 
                    : "Limite de filiais atingido.",
            LimiteFiliais = matriz.LimiteFiliais,
            FiliaisAtuais = filiaisAtivas,
            FiliaisDisponiveis = disponiveis
        };

        AdicionaRetorno(resultadoFinal);
        return RetornaProcessamento();
    }

    // ============================================
    // CONSULTA E LISTAGEM
    // ============================================

    /// <summary>
    /// Lista a hierarquia completa de um workspace (matriz e filiais)
    /// </summary>
    public async Task<RespostaProcessamento> ListarHierarquiaAsync(
        Guid idWorkspace,
        bool incluirInativos,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem visualizar a hierarquia do workspace.");
            return RetornaProcessamento();
        }

        // 2. Buscar hierarquia completa
        var (matriz, filiais) = await _uow.Workspaces.ObterHierarquiaCompleta(idWorkspace, incluirInativos);

        if (matriz == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Mapear filiais
        var filiaisDtos = new List<object>();
        foreach (var filial in filiais)
        {
            var quantidadeFiliais = await _uow.Workspaces.ContarFiliaisAtivas(filial.IdWorkspace);
            filiaisDtos.Add(new
            {
                filial.IdWorkspace,
                filial.IdWorkspacePai,
                NomeWorkspace = filial.NomeWorkspace,
                filial.Slug,
                filial.Dominio,
                Plano = filial.Plano.ToString(),
                filial.LimiteFiliais,
                QuantidadeFiliais = quantidadeFiliais,
                filial.IndAtivo,
                filial.DataCriacao
            });
        }

        // 4. Mapear matriz
        var quantidadeFiliaisMatriz = await _uow.Workspaces.ContarFiliaisAtivas(matriz.IdWorkspace);
        var matrizDto = new
        {
            matriz.IdWorkspace,
            matriz.IdWorkspacePai,
            NomeWorkspace = matriz.NomeWorkspace,
            matriz.Slug,
            matriz.Dominio,
            Plano = matriz.Plano.ToString(),
            matriz.LimiteFiliais,
            QuantidadeFiliais = quantidadeFiliaisMatriz,
            matriz.IndAtivo,
            matriz.DataCriacao
        };

        var filiaisAtivas = filiais.Count(f => f.IndAtivo);

        // 5. Retornar resultado
        var resultado = new
        {
            Mensagem = "Hierarquia obtida com sucesso.",
            WorkspaceMatriz = matrizDto,
            Filiais = filiaisDtos,
            TotalFiliais = filiais.Count,
            FiliaisAtivas = filiaisAtivas
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    // ============================================
    // TRANSFERÊNCIA
    // ============================================

    /// <summary>
    /// Transfere uma filial para outra matriz
    /// </summary>
    public async Task<RespostaProcessamento> TransferirFilialAsync(
        Guid idWorkspaceFilial,
        Guid idNovaMatriz,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar filial
        var filial = await _uow.Workspaces.ObterPorId(idWorkspaceFilial);
        if (filial == null || filial.IdWorkspacePai == null)
        {
            AddErroProcessamento("Workspace filial não encontrado ou não é uma filial.");
            return RetornaProcessamento();
        }

        // 2. Validar se solicitante é admin da filial ou da matriz atual
        var ehAdminFilial = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspaceFilial);
        var ehAdminMatrizAtual = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, filial.IdWorkspacePai.Value);
        
        if (!ehAdminFilial && !ehAdminMatrizAtual)
        {
            AddErroProcessamento("Apenas administradores da filial ou da matriz atual podem transferir filiais.");
            return RetornaProcessamento();
        }

        // 3. Validar nova matriz
        var novaMatriz = await _uow.Workspaces.ObterPorId(idNovaMatriz);
        if (novaMatriz == null || novaMatriz.IdWorkspacePai != null)
        {
            AddErroProcessamento("Nova matriz não encontrada ou não é um workspace matriz.");
            return RetornaProcessamento();
        }

        // 4. Validar limite da nova matriz
        if (!await _uow.Workspaces.PodeAdicionarFilial(idNovaMatriz))
        {
            AddErroProcessamento("A nova matriz atingiu o limite de filiais.");
            return RetornaProcessamento();
        }

        // 5. Gerar token de confirmação
        var token = await GerarTokenConfirmacao(
            idNovaMatriz,
            idUsuarioSolicitante,
            TipoAcaoWorkspace.TransferirFilialParaMatriz,
            new { IdWorkspaceFilial = idWorkspaceFilial, IdNovaMatriz = idNovaMatriz }
        );

        // 6. Retornar resultado
        var resultado = new
        {
            Mensagem = "Transferência requer confirmação. Token gerado.",
            RequerConfirmacao = true,
            TokenConfirmacao = token.Token,
            DataExpiracao = token.DataExpiracao
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    /// <summary>
    /// Transforma uma matriz em filial de outra matriz
    /// </summary>
    public async Task<RespostaProcessamento> TransferirMatrizParaFilialAsync(
        Guid idWorkspaceMatriz,
        Guid idNovaMatriz,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin da matriz atual
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspaceMatriz);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem transformar matriz em filial.");
            return RetornaProcessamento();
        }

        // 2. Validar matriz atual
        var matrizAtual = await _uow.Workspaces.ObterComFiliais(idWorkspaceMatriz);
        if (matrizAtual == null || matrizAtual.IdWorkspacePai != null)
        {
            AddErroProcessamento("Workspace não encontrado ou não é uma matriz.");
            return RetornaProcessamento();
        }

        // 3. Validar se tem filiais
        var filiaisAtivas = await _uow.Workspaces.ContarFiliaisAtivas(idWorkspaceMatriz);
        if (filiaisAtivas > 0)
        {
            AddErroProcessamento("Não é possível transformar uma matriz com filiais ativas em filial. Desvincule ou transfira as filiais primeiro.");
            return RetornaProcessamento();
        }

        // 4. Validar nova matriz
        var novaMatriz = await _uow.Workspaces.ObterPorId(idNovaMatriz);
        if (novaMatriz == null || novaMatriz.IdWorkspacePai != null)
        {
            AddErroProcessamento("Nova matriz não encontrada ou não é um workspace matriz.");
            return RetornaProcessamento();
        }

        // 5. Validar limite
        if (!await _uow.Workspaces.PodeAdicionarFilial(idNovaMatriz))
        {
            AddErroProcessamento("A nova matriz atingiu o limite de filiais.");
            return RetornaProcessamento();
        }

        // 6. Gerar token de confirmação
        var token = await GerarTokenConfirmacao(
            idNovaMatriz,
            idUsuarioSolicitante,
            TipoAcaoWorkspace.TransferirMatrizParaFilial,
            new { IdWorkspaceMatriz = idWorkspaceMatriz, IdNovaMatriz = idNovaMatriz }
        );

        // 7. Retornar resultado
        var resultado = new
        {
            Mensagem = "Transformação de matriz em filial requer confirmação. Token gerado.",
            RequerConfirmacao = true,
            TokenConfirmacao = token.Token,
            DataExpiracao = token.DataExpiracao
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    // ============================================
    // EXCLUSÃO
    // ============================================

    /// <summary>
    /// Exclui um workspace (matriz ou filial)
    /// </summary>
    public async Task<RespostaProcessamento> ExcluirWorkspaceAsync(
        Guid idWorkspace,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem excluir workspaces.");
            return RetornaProcessamento();
        }

        // 2. Buscar workspace
        var workspace = await _uow.Workspaces.ObterComFiliais(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Se for filial, pode excluir diretamente
        if (workspace.IdWorkspacePai != null)
        {
            workspace.IndAtivo = false;
            _uow.Workspaces.Atualizar(workspace);
            
            var sucesso = await _uow.CommitAsync();
            if (!sucesso)
            {
                AddErroProcessamento("Erro ao excluir workspace. Tente novamente.");
                return RetornaProcessamento();
            }

            var resultado = new
            {
                Mensagem = "Workspace filial excluído com sucesso.",
                RequerConfirmacao = false
            };

            AdicionaRetorno(resultado);
            return RetornaProcessamento();
        }

        // 4. Se for matriz, verificar filiais
        var filiais = await _uow.Workspaces.ObterFiliais(idWorkspace, incluirInativos: false);
        
        if (filiais.Count == 0)
        {
            // Matriz sem filiais, pode excluir
            workspace.IndAtivo = false;
            _uow.Workspaces.Atualizar(workspace);
            
            var sucesso = await _uow.CommitAsync();
            if (!sucesso)
            {
                AddErroProcessamento("Erro ao excluir workspace. Tente novamente.");
                return RetornaProcessamento();
            }

            var resultado = new
            {
                Mensagem = "Workspace matriz excluído com sucesso.",
                RequerConfirmacao = false
            };

            AdicionaRetorno(resultado);
            return RetornaProcessamento();
        }

        // 5. Matriz com filiais, requer confirmação
        var token = await GerarTokenConfirmacao(
            idWorkspace,
            idUsuarioSolicitante,
            TipoAcaoWorkspace.ExclusaoMatrizComFiliais,
            new { IdWorkspace = idWorkspace, QuantidadeFiliais = filiais.Count }
        );

        var resultadoComConfirmacao = new
        {
            Mensagem = "Exclusão de matriz com filiais requer confirmação. Token gerado.",
            RequerConfirmacao = true,
            TokenConfirmacao = token.Token,
            DataExpiracao = token.DataExpiracao,
            QuantidadeFiliais = filiais.Count,
            NomesFiliais = filiais.Select(f => f.NomeWorkspace).ToList()
        };

        AdicionaRetorno(resultadoComConfirmacao);
        return RetornaProcessamento();
    }

    // ============================================
    // DESVINCULAÇÃO
    // ============================================

    /// <summary>
    /// Desvincula filiais de uma matriz, transformando-as em matrizes independentes
    /// </summary>
    public async Task<RespostaProcessamento> DesvincularFiliaisAsync(
        Guid idWorkspaceMatriz,
        List<Guid> idsFiliais,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin da matriz
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspaceMatriz);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem desvincular filiais.");
            return RetornaProcessamento();
        }

        // 2. Validar matriz
        var matriz = await _uow.Workspaces.ObterPorId(idWorkspaceMatriz);
        if (matriz == null || matriz.IdWorkspacePai != null)
        {
            AddErroProcessamento("Workspace matriz não encontrado ou não é uma matriz.");
            return RetornaProcessamento();
        }

        // 3. Validar filiais
        var filiaisValidas = 0;
        foreach (var idFilial in idsFiliais)
        {
            if (await _uow.Workspaces.IsFilialDe(idFilial, idWorkspaceMatriz))
                filiaisValidas++;
        }

        if (filiaisValidas == 0)
        {
            AddErroProcessamento("Nenhuma filial válida encontrada.");
            return RetornaProcessamento();
        }

        // 4. Gerar token de confirmação
        var token = await GerarTokenConfirmacao(
            idWorkspaceMatriz,
            idUsuarioSolicitante,
            TipoAcaoWorkspace.DesvincularFiliais,
            new { IdWorkspaceMatriz = idWorkspaceMatriz, IdsFiliais = idsFiliais }
        );

        // 5. Retornar resultado
        var resultado = new
        {
            Mensagem = "Desvinculação de filiais requer confirmação. Token gerado.",
            RequerConfirmacao = true,
            TokenConfirmacao = token.Token,
            DataExpiracao = token.DataExpiracao,
            QuantidadeFiliaisDesvinculadas = filiaisValidas
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    // ============================================
    // CONFIRMAÇÃO DE AÇÕES
    // ============================================

    /// <summary>
    /// Confirma uma ação que requer token de confirmação
    /// </summary>
    public async Task<RespostaProcessamento> ConfirmarAcaoAsync(
        string token,
        Guid idUsuario)
    {
        // 1. Validar token
        var tokenEntity = await _uow.TokensConfirmaAcao.ObterPorToken(token);
        if (tokenEntity == null)
        {
            AddErroProcessamento("Token não encontrado.");
            return RetornaProcessamento();
        }

        if (tokenEntity.IsUsado)
        {
            AddErroProcessamento("Token já foi utilizado.");
            return RetornaProcessamento();
        }

        if (tokenEntity.DataExpiracao < DateTime.UtcNow)
        {
            AddErroProcessamento("Token expirado.");
            return RetornaProcessamento();
        }

        if (tokenEntity.IdUsuario != idUsuario)
        {
            AddErroProcessamento("Token não pertence a este usuário.");
            return RetornaProcessamento();
        }

        // 2. Executar ação baseada no tipo
        var (sucesso, mensagem) = tokenEntity.TipoAcao switch
        {
            TipoAcaoWorkspace.ExclusaoMatrizComFiliais => await ExecutarExclusaoMatrizComFiliais(tokenEntity.DadosAcao),
            TipoAcaoWorkspace.TransferirFilialParaMatriz => await ExecutarTransferenciaFilial(tokenEntity.DadosAcao),
            TipoAcaoWorkspace.TransferirMatrizParaFilial => await ExecutarTransferenciaMatrizParaFilial(tokenEntity.DadosAcao),
            TipoAcaoWorkspace.DesvincularFiliais => await ExecutarDesvinculacaoFiliais(tokenEntity.DadosAcao),
            _ => (false, "Tipo de ação desconhecido.")
        };

        if (!sucesso)
        {
            AddErroProcessamento(mensagem);
            return RetornaProcessamento();
        }

        // 3. Marcar token como usado
        await _uow.TokensConfirmaAcao.MarcarComoUsado(tokenEntity.IdToken);
        await _uow.CommitAsync();

        // 4. Retornar resultado
        var resultado = new
        {
            Mensagem = mensagem,
            TipoAcao = tokenEntity.TipoAcao.ToString()
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    // ============================================
    // ATUALIZAÇÃO DE LIMITE
    // ============================================

    /// <summary>
    /// Atualiza o limite de filiais de um workspace matriz
    /// </summary>
    public async Task<RespostaProcessamento> AtualizarLimiteFiliaisAsync(
        Guid idWorkspace,
        int novoLimite,
        Guid idUsuarioSolicitante)
    {
        // 1. Validar se solicitante é admin do workspace
        var ehAdmin = await _uow.UsuariosWorkspace.UsuarioEhAdmin(idUsuarioSolicitante, idWorkspace);
        if (!ehAdmin)
        {
            AddErroProcessamento("Apenas administradores podem atualizar limite de filiais.");
            return RetornaProcessamento();
        }

        // 2. Buscar workspace
        var workspace = await _uow.Workspaces.ObterPorId(idWorkspace);
        if (workspace == null)
        {
            AddErroProcessamento("Workspace não encontrado.");
            return RetornaProcessamento();
        }

        // 3. Validar se é uma matriz
        if (workspace.IdWorkspacePai != null)
        {
            AddErroProcessamento("Apenas workspaces matriz podem ter limite de filiais configurado.");
            return RetornaProcessamento();
        }

        // 4. Validar se o novo limite não é menor que a quantidade atual de filiais
        var filiaisAtivas = await _uow.Workspaces.ContarFiliaisAtivas(idWorkspace);
        if (novoLimite < filiaisAtivas)
        {
            AddErroProcessamento($"O novo limite ({novoLimite}) não pode ser menor que a quantidade atual de filiais ativas ({filiaisAtivas}).");
            return RetornaProcessamento();
        }

        // 5. Atualizar limite
        var limiteAnterior = workspace.LimiteFiliais;
        workspace.LimiteFiliais = novoLimite;
        _uow.Workspaces.Atualizar(workspace);

        // 6. Commit
        var sucesso = await _uow.CommitAsync();
        if (!sucesso)
        {
            AddErroProcessamento("Erro ao atualizar limite de filiais. Tente novamente.");
            return RetornaProcessamento();
        }

        // 7. Retornar resultado
        var resultado = new
        {
            Mensagem = "Limite de filiais atualizado com sucesso.",
            LimiteAnterior = limiteAnterior,
            LimiteAtual = novoLimite
        };

        AdicionaRetorno(resultado);
        return RetornaProcessamento();
    }

    // ============================================
    // MÉTODOS AUXILIARES PRIVADOS
    // ============================================

    private async Task<TokenConfirmaAcao> GerarTokenConfirmacao(
        Guid idWorkspace,
        Guid idUsuario,
        TipoAcaoWorkspace tipoAcao,
        object dadosAcao)
    {
        var token = new TokenConfirmaAcao
        {
            IdToken = Guid.NewGuid(),
            IdWorkspace = idWorkspace,
            IdUsuario = idUsuario,
            TipoAcao = tipoAcao,
            Token = GerarTokenAleatorio(),
            DadosAcao = JsonSerializer.Serialize(dadosAcao),
            DataCriacao = DateTime.UtcNow,
            DataExpiracao = DateTime.UtcNow.AddHours(TOKEN_EXPIRACAO_HORAS),
            IsUsado = false
        };

        _uow.TokensConfirmaAcao.Adicionar(token);
        await _uow.CommitAsync();

        return token;
    }

    private static string GerarTokenAleatorio()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, 8)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    private static string GerarSlug(string nome)
    {
        var slug = nome.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("ã", "a").Replace("á", "a").Replace("â", "a").Replace("à", "a")
            .Replace("é", "e").Replace("ê", "e")
            .Replace("í", "i")
            .Replace("ó", "o").Replace("ô", "o").Replace("õ", "o")
            .Replace("ú", "u").Replace("ü", "u")
            .Replace("ç", "c");

        // Remove caracteres especiais
        var sb = new StringBuilder();
        foreach (var c in slug)
        {
            if (char.IsLetterOrDigit(c) || c == '-')
                sb.Append(c);
        }

        return sb.ToString().Trim('-');
    }

    // ============================================
    // EXECUÇÃO DE AÇÕES CONFIRMADAS
    // ============================================

    private async Task<(bool Sucesso, string Mensagem)> ExecutarExclusaoMatrizComFiliais(string dadosJson)
    {
        try
        {
            var dados = JsonSerializer.Deserialize<Dictionary<string, object>>(dadosJson);
            if (dados == null || !dados.ContainsKey("IdWorkspace"))
                return (false, "Dados da ação inválidos.");

            var idWorkspace = Guid.Parse(dados["IdWorkspace"].ToString()!);
            
            var workspace = await _uow.Workspaces.ObterComFiliais(idWorkspace);
            if (workspace == null)
                return (false, "Workspace não encontrado.");

            // Desativar matriz
            workspace.IndAtivo = false;
            _uow.Workspaces.Atualizar(workspace);

            // Desativar todas as filiais
            var filiais = await _uow.Workspaces.ObterFiliais(idWorkspace, incluirInativos: false);
            foreach (var filial in filiais)
            {
                filial.IndAtivo = false;
                _uow.Workspaces.Atualizar(filial);
            }

            await _uow.CommitAsync();
            return (true, $"Workspace matriz e {filiais.Count} filial(is) excluídos com sucesso.");
        }
        catch (Exception ex)
        {
            return (false, $"Erro ao executar exclusão: {ex.Message}");
        }
    }

    private async Task<(bool Sucesso, string Mensagem)> ExecutarTransferenciaFilial(string dadosJson)
    {
        try
        {
            var dados = JsonSerializer.Deserialize<Dictionary<string, object>>(dadosJson);
            if (dados == null || !dados.ContainsKey("IdWorkspaceFilial") || !dados.ContainsKey("IdNovaMatriz"))
                return (false, "Dados da ação inválidos.");

            var idFilial = Guid.Parse(dados["IdWorkspaceFilial"].ToString()!);
            var idNovaMatriz = Guid.Parse(dados["IdNovaMatriz"].ToString()!);

            var filial = await _uow.Workspaces.ObterPorId(idFilial);
            if (filial == null)
                return (false, "Filial não encontrada.");

            filial.IdWorkspacePai = idNovaMatriz;
            _uow.Workspaces.Atualizar(filial);
            await _uow.CommitAsync();

            return (true, "Filial transferida com sucesso.");
        }
        catch (Exception ex)
        {
            return (false, $"Erro ao executar transferência: {ex.Message}");
        }
    }

    private async Task<(bool Sucesso, string Mensagem)> ExecutarTransferenciaMatrizParaFilial(string dadosJson)
    {
        try
        {
            var dados = JsonSerializer.Deserialize<Dictionary<string, object>>(dadosJson);
            if (dados == null || !dados.ContainsKey("IdWorkspaceMatriz") || !dados.ContainsKey("IdNovaMatriz"))
                return (false, "Dados da ação inválidos.");

            var idMatriz = Guid.Parse(dados["IdWorkspaceMatriz"].ToString()!);
            var idNovaMatriz = Guid.Parse(dados["IdNovaMatriz"].ToString()!);

            var matriz = await _uow.Workspaces.ObterPorId(idMatriz);
            if (matriz == null)
                return (false, "Matriz não encontrada.");

            matriz.IdWorkspacePai = idNovaMatriz;
            matriz.LimiteFiliais = 0; // Filial não pode ter filiais
            _uow.Workspaces.Atualizar(matriz);
            await _uow.CommitAsync();

            return (true, "Workspace transformado em filial com sucesso.");
        }
        catch (Exception ex)
        {
            return (false, $"Erro ao executar transformação: {ex.Message}");
        }
    }

    private async Task<(bool Sucesso, string Mensagem)> ExecutarDesvinculacaoFiliais(string dadosJson)
    {
        try
        {
            var dados = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(dadosJson);
            if (dados == null || !dados.ContainsKey("IdsFiliais"))
                return (false, "Dados da ação inválidos.");

            var idsFiliais = JsonSerializer.Deserialize<List<Guid>>(dados["IdsFiliais"].GetRawText());
            if (idsFiliais == null || idsFiliais.Count == 0)
                return (false, "Nenhuma filial especificada.");

            var desvinculadas = 0;
            foreach (var idFilial in idsFiliais)
            {
                var filial = await _uow.Workspaces.ObterPorId(idFilial);
                if (filial != null && filial.IdWorkspacePai != null)
                {
                    filial.IdWorkspacePai = null; // Transforma em matriz independente
                    _uow.Workspaces.Atualizar(filial);
                    desvinculadas++;
                }
            }

            await _uow.CommitAsync();
            return (true, $"{desvinculadas} filial(is) desvinculada(s) com sucesso.");
        }
        catch (Exception ex)
        {
            return (false, $"Erro ao executar desvinculação: {ex.Message}");
        }
    }
}
