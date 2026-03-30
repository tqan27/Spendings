using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Spendings.Application.DTOs;

namespace Spendings.Application.Features.Spendings.Commands.CreateSpendings
{
    //user only provides amount, categoryId, accountId
    public class CreateSpendingsCommand : IRequest<ResponseTransactionDtos>
    {
        public required decimal? SpendingAmount { get; set; }
        public required string CategoryId { get; set; }
        public required string AccountId { get; set; }

    }
}
