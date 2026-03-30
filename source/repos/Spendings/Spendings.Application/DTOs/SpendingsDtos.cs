using System;

namespace Spendings.Application.DTOs
{
    // Daily Spendings Transactions
    public class CreateTransactionDtos
    {
        public required decimal Amount { get; set; }
        public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        //public string? Description { get; set; }
        public required int CategoryId { get; set; }
        public required int AccountId { get; set; }
    }

    public class ResponseTransactionDtos
    {
        public required int Id { get; set; }
        public required decimal Amount { get; set; }
        public required DateOnly Date { get; set; }
        //public string? Description { get; set; }
        public required DateOnly CreatedAt { get; set; }
        public required int CategoryId { get; set; }
        public required int AccountId { get; set; }
    }

    //public class UpdateTransactionDtos
    //{
    //    public decimal? Amount { get; set; }
    //    public string? Description { get; set; }
    //}

    // Accounts such as bank accounts, e-wallets, cash, etc.
    public class CreateAccountDtos
    {
        public required string Name { get; set; }
        public required decimal Balance { get; set; }

        //public required string Type { get; set; }
        //public required string Currency { get; set; }
    }
    public class ResponseAccountDtos
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required decimal Balance { get; set; }

        //public required string Type { get; set; }
        //public required string Currency { get; set; }
    }

    // Transfers money between banks accounts, e-wallets, cash, etc.
    public class CreateTransferDtos
    {
        public required decimal Amount { get; set; }
        public required DateTime Date { get; set; }
        public required int FromAccountId { get; set; }
        public required int ToAccountId { get; set; }
        public string? Description { get; set; }
    }
    public class ResponseTransferDtos
    {
        public required int Id { get; set; }
        public required decimal Amount { get; set; }
        public required DateTime Date { get; set; }
        public required int FromAccountId { get; set; }
        public required int ToAccountId { get; set; }
        public string? Description { get; set; }
    }

    // Categories such as food, transport, entertainment, etc.
    public class ResponseCategoryDtos
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        //public required string Type { get; set; }
    }
}
