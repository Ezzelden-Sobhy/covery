using Microsoft.EntityFrameworkCore.Storage;

namespace Data.UnitOfWork
{
    public interface IUnitOfWork
    {
       Task<IDbContextTransaction> BeginTransactionAsync();
        IDbContextTransaction BeginTransaction();
        public IExecutionStrategy StartExecutionStrategy();
        int SaveChanges(bool isTransaction);
        Task<int> SaveChangesAsync(bool isTransaction);
    }
}
