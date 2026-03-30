namespace Spendings.Domain.Entities
{
    public class SpendingsAccount //bank accounts, e-wallets, cash, etc.
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Balance { get; set; }
        //public string? Currency { get; set; }

        public ICollection<SpendingsTransaction>? Transactions { get; set; }
        public ICollection<SpendingsTransfer>? OutgoingTransfers { get; set; }
        public ICollection<SpendingsTransfer>? IncomingTransfers { get; set; }
    }
}