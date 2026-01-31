namespace ControleDeGastos.Domain.Common;

/// <summary>
/// Representa a classe base para todas as entidades do domínio.
/// Garante que cada entidade tenha um identificador único.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// O identificador único da entidade.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Construtor da entidade base.
    /// Inicializa uma nova instância da entidade com um novo Guid.
    /// </summary>
    protected BaseEntity()
    {
        Id = Guid.NewGuid();
    }
}