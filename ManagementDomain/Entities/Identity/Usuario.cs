
using ManagementDomain.Entities.Organization;

namespace ManagementDomain.Entities.Identity;

public class Usuario
{
    public Usuario() { } // EF OK

    public Guid IdUsuario { get; set; }
    public string? NomeUsuario { get; set; } = default!;
    public string? Email { get; set; } = default!;
    public string? Cpf { get; set; } = default!;
    public bool IndAceitaConvite { get; set; }
    public bool ContaAtivada { get; set; } = false;
    public DateTime? DataAtivacao { get; set; }

    // Navigation Properties para relação N:N
    public ICollection<UsuarioWorkspace> UsuarioWorkspace { get; set; } = [];
    public ICollection<TokenAtivacaoConta> TokensAtivacao { get; set; } = [];

    public Usuario(string? nome, string? email, string cpf)
    {
        IdUsuario = Guid.NewGuid();
        NomeUsuario = nome;
        Email = email;
        Cpf = cpf;
        IndAceitaConvite = false;
        ContaAtivada = false;
    }

    public void AtualizarPerfil(string nome, string cpf, bool aceitaConvite)
    {
        NomeUsuario = nome;
        Cpf = cpf;
        IndAceitaConvite = aceitaConvite;
    }
    
    /// <summary>
    /// Ativa a conta do usuário
    /// </summary>
    public void AtivarConta()
    {
        ContaAtivada = true;
        DataAtivacao = DateTime.UtcNow;
    }
}