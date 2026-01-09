namespace Pagamento.Domain.ValueObjects;

/// <summary>
/// Status possíveis de um pagamento
/// </summary>
public enum PagamentoStatus
{
    /// <summary>
    /// Pagamento pendente
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Pagamento aprovado
    /// </summary>
    Approved = 1,

    /// <summary>
    /// Pagamento rejeitado
    /// </summary>
    Rejected = 2,

    /// <summary>
    /// Pagamento cancelado
    /// </summary>
    Cancelled = 3
}

