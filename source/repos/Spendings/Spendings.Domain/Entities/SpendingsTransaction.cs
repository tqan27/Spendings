namespace Spendings.Domain.Entities
{
    public class SpendingsTransaction //spending transaction, e.g., a purchase, food, entertainment etc.
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        //public string? Description { get; set; }
        public DateOnly CreatedAt { get; set; }

        public int CategoryId { get; set; }
        public SpendingsCategory? Category { get; set; }

        public int AccountId { get; set; }
        public SpendingsAccount? Account { get; set; }
    }
}
