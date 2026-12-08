
using InventoryManagement.Application.Common.Exceptions;
using InventoryManagement.Application.Common.Interfaces.Categories.Command;
using InventoryManagement.Application.Common.Interfaces.Categories.Queries;
using InventoryManagement.Application.Common.Models;
using InventoryManagement.Domain.Entities;
using MediatR;


namespace InventoryManagement.Application.Features.Categories.Command.CreateCategory
{

    public sealed class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CreatedResponse>
    {
        private readonly ICategoryCommandRepository _categoyQueryrepository;
        private readonly ICategoryQueryRepository _categoryQueryRepository;

        public CreateCategoryCommandHandler(ICategoryCommandRepository repository, ICategoryQueryRepository categoryQueryRepository)
        {
            _categoyQueryrepository = repository;
            _categoryQueryRepository = categoryQueryRepository;
        }

        public async Task<CreatedResponse> Handle(CreateCategoryCommand request,CancellationToken cancellationToken)
        {

            var category = new Category { Id = Guid.NewGuid(), Name = request.Name };

            var existsCategoryName = await _categoryQueryRepository.ExistsByCategoryNameAsync(category, cancellationToken);

            if (existsCategoryName)
                throw new ConflictException("Ya existe una categoria con ese nombre.");

            var id = await _categoyQueryrepository.CreateAsync(category,cancellationToken);

            return new CreatedResponse(category.Id, "La categoria fue creada exitosamente");
        }
    }

}