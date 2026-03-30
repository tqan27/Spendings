namespace Spendings.Domain.Entities
{
    public class SpendingsCategory // category such as food, transport, entertainment, etc.
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        //public string? Type { get; set; }

        public ICollection<SpendingsTransaction>? Transactions { get; set; }
    }
}