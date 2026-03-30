using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Spendings.Application.DTOs;
using Spendings.Application.Interfaces;
using Spendings.Domain.Entities;


namespace Spendings.Application.Features.Spendings.Commands.CreateSpendings
{
    public class CreateSpendingsHandler : IRequestHandler<CreateSpendingsCommand, ResponseTransactionDtos>
    {
        private readonly ISpendingsServices _services;

        public CreateSpendingsHandler(ISpendingsServices services)
        {
            _services = services;
        }

        public async Task<ResponseTransactionDtos> Handle(CreateSpendingsCommand request, CancellationToken cancellationToken)
        {
            var transaction = new SpendingsTransaction
            {
                Amount = request.SpendingAmount ?? 0,
                CategoryId = int.Parse(request.CategoryId),
                AccountId = int.Parse(request.AccountId),
                CreatedAt = DateOnly.FromDateTime(DateTime.Now)
            };

            await _services.AddAsync(transaction);

            return new ResponseTransactionDtos
            {
                Id = transaction.Id,
                Amount = request.SpendingAmount ?? 0,
                Date = DateOnly.FromDateTime(DateTime.Now),
                //Description = transaction.Description,
                CreatedAt = DateOnly.FromDateTime(DateTime.Now),
                CategoryId = int.Parse(request.CategoryId),
                AccountId = int.Parse(request.AccountId)
            };
        }
    }
}
