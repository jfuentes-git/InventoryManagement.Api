
namespace InventoryManagement.Application.Common.Interfaces.UnitOfWork
{
    public interface IUnitOfWork
    {
        Task<T> ExecuteAsync<T>(Func<Task<T>> operation,CancellationToken cancellationToken);
        Task ExecuteAsync(Func<Task> operation, CancellationToken cancellationToken);
    }

}
