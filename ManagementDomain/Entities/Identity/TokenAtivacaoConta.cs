namespace ManagementDomain.Entities.Identity;

/// <summary>
/// Token para ativação de conta de usuário via email
/// </summary>
public class TokenAtivacaoConta
{
    public Guid IdToken { get; set; } = Guid.NewGuid();
    public Guid IdUsuario { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime DataExpiracao { get; set; }
    public bool IsUsado { get; set; } = false;
    public DateTime? UsadoEm { get; set; }
    public int TentativasValidacao { get; set; } = 0;
    public string? IpOrigem { get; set; }
    
    // Navigation Properties
    public virtual Usuario Usuario { get; set; } = null!;
    
    /// <summary>
    /// Verifica se o token está válido para uso
    /// </summary>
    /// <returns>True se o token não foi usado, não expirou e não excedeu tentativas</returns>
    public bool EstaValido() 
        => !IsUsado 
        && DateTime.UtcNow <= DataExpiracao 
        && TentativasValidacao < 5;
    
    /// <summary>
    /// Marca o token como usado
    /// </summary>
    public void MarcarComoUsado()
    {
        IsUsado = true;
        UsadoEm = DateTime.UtcNow;
    }
    
    /// <summary>
    /// Registra uma tentativa de validação (proteção contra brute force)
    /// </summary>
    public void RegistrarTentativa()
    {
        TentativasValidacao++;
    }
}

