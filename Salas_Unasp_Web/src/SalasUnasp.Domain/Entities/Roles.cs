namespace SalasUnasp.Domain;

/// <summary>Todos os usuários têm o mesmo nível de acesso nesta versão.</summary>
public static class Roles
{
    public const string User = "Usuario";
    // Aliases mantidos para compatibilidade do serviço de checklist já existente.
    public const string Technician = User;
    public const string Manager = User;
}
