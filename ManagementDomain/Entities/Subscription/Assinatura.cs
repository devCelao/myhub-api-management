using ManagementDomain.Entities.Organization;

namespace ManagementDomain.Entities.Subscription;

public class Assinatura
{
    public Assinatura() { } // EF  OK
    public Guid IdAssinatura { get; set; } = default!;
    public Guid IdWorkspace { get; set; } = default!;
    public string CodPlano { get; set; } = default!;
    public DateTime DataInicio { get; set; }
    public DateTime? DataFim { get; set; }
    public bool IndAssinaturaAtiva { get; set; }

    // Navigation Properties
    public virtual Workspace Workspace { get; set; } = default!;

    // Regras de Negócio
    public Assinatura(Guid idWorkspace, string codPlano)
    {
        IdAssinatura = Guid.NewGuid();
        IdWorkspace = idWorkspace;
        CodPlano = codPlano;
        DataInicio = DateTime.UtcNow;
        IndAssinaturaAtiva = true;
    }

    public void Ativar(DateTime? dataFim = null)
    {
        IndAssinaturaAtiva = true;
        DataFim = dataFim;
    }
    public void Desativar()
    {
        IndAssinaturaAtiva = false;
        DataFim = DateTime.UtcNow;
    }

    public void AlterarPlano(string codPlano) 
        => CodPlano = codPlano;

}
