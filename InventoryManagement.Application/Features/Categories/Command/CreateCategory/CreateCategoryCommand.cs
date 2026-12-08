
using InventoryManagement.Application.Common.Models;
using MediatR;

namespace InventoryManagement.Application.Features.Categories.Command.CreateCategory
{
    public record CreateCategoryCommand(string Name) : IRequest<CreatedResponse>;

}
