using MediatR;
using Spendings.Application.Interfaces;
using Spendings.Domain.Entities;
using Spendings.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spendings.Application.Features.Accounts.Commands.CreateAccount
{
    public class CreateAccountHandler : IRequestHandler<CreateAccountCommand, ResponseAccountDtos>
    {
        private readonly ISpendingsServices _services;

        public CreateAccountHandler(ISpendingsServices services)
        {
            _services = services;
        }

        public async Task<ResponseAccountDtos> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            var account = new SpendingsAccount
            {
                Name = request.Name,
                Balance = request.Balance,
            };

            await _services.AddAccountSync(account);

            return new ResponseAccountDtos
            {
                Id = account.Id,
                Name = request.Name,
                Balance = request.Balance,
            };
        }
    }
}
