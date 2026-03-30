using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Spendings.Application.DTOs;
using Spendings.Application.Interfaces;
using Spendings.Domain.Entities;

namespace Spendings.Application.Features.Transfers.Commands.CreateTransfers
{
    public class CreateTransfersHandler : IRequestHandler<CreateTransfersCommand, ResponseTransferDtos>
    {
        private readonly ISpendingsServices _services;

        public CreateTransfersHandler(ISpendingsServices services)
        {
            _services = services;
        }

        public async Task<ResponseTransferDtos> Handle(CreateTransfersCommand request, CancellationToken cancellationToken)
        {
            var transfer = new SpendingsTransfer
            {
                Amount = request.Amount,
                Description = request.Description,
                FromAccountId = request.FromAccountId,
                Date = DateOnly.FromDateTime(DateTime.Now),
                ToAccountId = request.ToAccountId,
            };

            await _services.AddTransferAsync(transfer);

            return new ResponseTransferDtos
            {
                Id = transfer.Id,
                Amount = request.Amount,
                Description = request.Description,
                FromAccountId = request.FromAccountId,
                ToAccountId = request.ToAccountId,
                Date = DateTime.Now
            };
        }
    }
}
