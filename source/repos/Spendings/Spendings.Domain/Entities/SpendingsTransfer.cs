namespace Spendings.Domain.Entities
{
    public class SpendingsTransfer //money transfer between accounts, e.g., from bank account to e-wallet
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateOnly Date { get; set; }
        public string? Description { get; set; }

        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }
        public SpendingsAccount? FromAccount { get; set; }
        public SpendingsAccount? ToAccount { get; set; }
    }
}