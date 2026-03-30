using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Spendings.Application.DTOs;
using Spendings.Application.Features.Accounts.Commands.CreateAccount;
using Spendings.Application.Features.Categories.Commands.CreateCategories;
using Spendings.Application.Features.Spendings.Commands.CreateSpendings;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Spendings.Application.Features.Transfers.Commands.CreateTransfers;


namespace Spendings.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SpendingsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SpendingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost] //Transcation
        public async Task<IActionResult> Create(CreateSpendingsCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("account")] //Account
        public async Task<IActionResult> CreateAccount(CreateAccountCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        [HttpPost("category")] //Category
        public async Task<IActionResult> CreateCategory(CreateCategoryCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("transfer")] //Transfer
        public async Task<IActionResult> CreateTransfer(CreateTransfersCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
