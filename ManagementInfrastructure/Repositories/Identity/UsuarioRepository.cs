using ManagementDomain.Entities.Identity;
using ManagementInfrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ManagementInfrastructure.Repositories.Identity;
/// <summary>
/// Repositório para operações relacionadas a usuários
/// </summary>
public interface IUsuarioRepository
{
    /// <summary>
    /// Adiciona um novo usuário
    /// </summary>
    void Adicionar(Usuario usuario);

    /// <summary>
    /// Atualiza um usuário existente
    /// </summary>
    void Atualizar(Usuario usuario);

    /// <summary>
    /// Obtém um usuário por email
    /// </summary>
    Task<Usuario?> ObterPorEmail(string email);

    /// <summary>
    /// Obtém um usuário por ID
    /// </summary>
    Task<Usuario?> ObterPorId(Guid idUsuario);

    /// <summary>
    /// Verifica se um email já está cadastrado
    /// </summary>
    Task<bool> EmailJaExiste(string email);
}
public class UsuarioRepository(ManagementContext context) : IUsuarioRepository
{
    private readonly ManagementContext _context = context;

    public void Adicionar(Usuario usuario)
        => _context.Usuarios.Add(usuario);

    public void Atualizar(Usuario usuario)
        => _context.Usuarios.Update(usuario);

    public async Task<Usuario?> ObterPorEmail(string email)
        => await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email);

    public async Task<Usuario?> ObterPorId(Guid idUsuario)
        => await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

    public async Task<bool> EmailJaExiste(string email)
        => await _context.Usuarios
            .AsNoTracking()
            .AnyAsync(u => u.Email == email);
}

