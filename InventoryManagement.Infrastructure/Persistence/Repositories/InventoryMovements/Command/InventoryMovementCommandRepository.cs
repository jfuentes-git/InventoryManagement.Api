

using Dapper;
using InventoryManagement.Application.Common.Interfaces.InventoryMovements.Command;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Infrastructure.Persistence.Transaction;
using System.Data.Common;

namespace InventoryManagement.Infrastructure.Persistence.Repositories.InventoryMovements.Command
{
    public sealed class InventoryMovementCommandRepository : IInventoryMovementCommandRepository
    {
        private readonly DbConnection _connection;
        private readonly TransactionContext _transactionContext;
        public InventoryMovementCommandRepository(DbConnection connection, TransactionContext transactionContext)
        {
            _connection = connection;
            _transactionContext = transactionContext;
        }

        public async Task<Guid> InsertMovementAsync(InventoryMovement inventoryMovement, CancellationToken cancellationToken)
        {
            const string sql = """
                               INSERT INTO InventoryMovements
                               (
                                Id,
                                ProductId,
                                MovementType,
                                Quantity,
                                CreatedAt
                               )
                                 VALUES
                               (
                               @Id,
                               @ProductId,
                               @MovementType,
                               @Quantity,
                               @CreatedAt
                               )
                              """;

            var command = new CommandDefinition(sql, inventoryMovement, transaction: _transactionContext.CurrentTransaction, cancellationToken: cancellationToken);
            await _connection.ExecuteAsync(command);

            return inventoryMovement.Id;
        }
        
    }
}


