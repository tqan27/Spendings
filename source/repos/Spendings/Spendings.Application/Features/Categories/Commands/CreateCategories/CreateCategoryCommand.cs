using MediatR;
using Spendings.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spendings.Application.Features.Categories.Commands.CreateCategories
{
    public class CreateCategoryCommand : IRequest<ResponseCategoryDtos>
    {
        public required string Name { get; set; }
    }
}
