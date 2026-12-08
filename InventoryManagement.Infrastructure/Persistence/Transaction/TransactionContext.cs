
using System.Data.Common;

namespace InventoryManagement.Infrastructure.Persistence.Transaction
{
    public class TransactionContext
    {
        public DbTransaction? CurrentTransaction { get; private set; }

        public void SetTransaction(DbTransaction transaction)
        {
            CurrentTransaction = transaction;
        }

        public void Clear()
        {
            CurrentTransaction = null;
        }
    }
}
