
using InventoryManagement.Application.Common.Interfaces.UnitOfWork;
using InventoryManagement.Infrastructure.Persistence.Transaction;
using System.Data;
using System.Data.Common;

namespace InventoryManagement.Infrastructure.Persistence.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DbConnection _connection;
        private readonly TransactionContext _transactionContext;

        public UnitOfWork(DbConnection connection, TransactionContext transaction)
        {
            _connection = connection;
            _transactionContext = transaction;
        }


        public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation, CancellationToken cancellationToken)
        {
            if (_connection.State != ConnectionState.Open)
            {
                await _connection.OpenAsync(cancellationToken);
            }

            if (_transactionContext.CurrentTransaction != null)
            {
                throw new InvalidOperationException(
                    "Ya existe una transacción activa."
                );
            }


            await using var transaction = await _connection.BeginTransactionAsync(cancellationToken);

            try
            {
                _transactionContext.SetTransaction(transaction);

                var result = await operation();

                //await transaction.CommitAsync(cancellationToken);

                await _transactionContext.CurrentTransaction!.CommitAsync(cancellationToken);

                return result;
            }
            catch
            {
                _transactionContext.CurrentTransaction?.RollbackAsync(cancellationToken);
                //await transaction.RollbackAsync(cancellationToken);
                throw;

            }
            finally
            {
                _transactionContext.Clear();
            }

        }

        public async Task ExecuteAsync(Func<Task> operation, CancellationToken cancellationToken)
        {
            if (_connection.State != ConnectionState.Open)
            {
                await _connection.OpenAsync(cancellationToken);
            }

            if (_transactionContext.CurrentTransaction != null)
            {
                throw new InvalidOperationException(
                    "Ya existe una transacción activa."
                );
            }


            await using var transaction = await _connection.BeginTransactionAsync(cancellationToken);

            try
            {
                _transactionContext.SetTransaction(transaction);

                await operation();

                await transaction.CommitAsync(cancellationToken);

            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            finally
            {
                _transactionContext.Clear();
            }
        }
    }
}
