using MediatR;
using Spendings.Application.DTOs;
using Spendings.Application.Interfaces;
using Spendings.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spendings.Application.Features.Categories.Commands.CreateCategories
{
    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, ResponseCategoryDtos>
    {
        private readonly ISpendingsServices _services;

        public CreateCategoryHandler(ISpendingsServices services)
        {
            _services = services;
        }

        public async Task<ResponseCategoryDtos> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = new SpendingsCategory
            {
                Name = request.Name,
            };
            await _services.AddCategoryAsync(category);
            return new ResponseCategoryDtos
            {
                Id = category.Id,
                Name = request.Name,
            };

        }
    }
}
