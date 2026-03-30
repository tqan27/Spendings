using MediatR;
using Spendings.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spendings.Application.Features.Accounts.Commands.CreateAccount
{
    //user requires to fill in account name and balance (e-wallet/savings)
    public class CreateAccountCommand : IRequest<ResponseAccountDtos>
    {
        public required string Name { get; set; }
        public required decimal Balance { get; set; }

    }
}
