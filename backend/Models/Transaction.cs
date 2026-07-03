namespace GastosBackend.Models
{
    /// <summary>
    /// Representa uma transação financeira.
    /// O tipo pode ser despesa ou receita.
    /// </summary>
    public class Transaction
    {
        public Guid Id { get; set; }
        public Guid PersonId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public TransactionType Type { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public enum TransactionType
    {
        Expense,
        Income
    }
}
