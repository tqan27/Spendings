using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Spendings.Application.DTOs;

namespace Spendings.Application.Features.Transfers.Commands.CreateTransfers
{
    public class CreateTransfersCommand : IRequest<ResponseTransferDtos>
    {
        public required decimal Amount { get; set; }
        public required string Description { get; set; }
        //public DateOnly Date { get; set; } = DateOnly.FromDate(Date.Now);
        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }
    }
}
