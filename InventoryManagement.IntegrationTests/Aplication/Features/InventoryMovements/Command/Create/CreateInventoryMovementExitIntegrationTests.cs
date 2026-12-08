
using InventoryManagement.Application.Features.InventoryMovements.Command.Create;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.Persistence.Repositories.Categories.Command;
using InventoryManagement.Infrastructure.Persistence.Repositories.InventoryMovements.Command;
using InventoryManagement.Infrastructure.Persistence.Repositories.Products.Command;
using InventoryManagement.Infrastructure.Persistence.Repositories.Products.Queries;
using InventoryManagement.Infrastructure.Persistence.Transaction;
using InventoryManagement.Infrastructure.Persistence.UnitOfWork;
using InventoryManagement.IntegrationTests.Infraestructure;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.IntegrationTests.Aplication.Features.InventoryMovements.Command.Create;

public sealed class CreateInventoryMovementExitIntegrationTests : SqliteIntegrationTestBase
{

    [Fact]
    public async Task Handle_ShouldCreateInventoryMovementAndUpdateProductStock_WhenMovementIsExit()
    {
        var transactionContext = new TransactionContext();
        var categoryCommandRepository = new CategoryCommandRepository(Connection);
        var productCommandRepository = new ProductCommandRepository(Connection, transactionContext);

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Electronics"
        };

        await categoryCommandRepository.CreateAsync(category ,CancellationToken.None);

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Laptop",
            Price = 1000,
            CategoryId = category.Id
        };

        product.ApplyMovement(MovementType.Entry, 10);

        await productCommandRepository.CreateAsync(product, CancellationToken.None);

        var handler = new CreateInventoryMovementCommandHandler(
            new ProductQueryRepository(Context),
            new InventoryMovementCommandRepository(Connection, transactionContext),
            new UnitOfWork(Connection, transactionContext),
            new ProductCommandRepository(Connection, new TransactionContext()));

        var command = new CreateInventoryMovementCommand(product.Id, MovementType.Exit, 3);

        await handler.Handle(command, CancellationToken.None);

        var updatedProduct = await Context.Products.AsNoTracking().FirstAsync(x => x.Id == product.Id);

        Assert.Equal(7, updatedProduct.Stock);

        var movement = await Context.InventoryMovements.AsNoTracking().FirstAsync();

        Assert.Equal(product.Id, movement.ProductId);
        Assert.Equal(3, movement.Quantity);
        Assert.Equal(MovementType.Exit, movement.MovementType);
    }
}