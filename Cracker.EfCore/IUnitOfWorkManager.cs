using System.Data;

namespace Cracker.EfCore;

public interface IUnitOfWorkManager
{
    Task<IUnitOfWork> BeginAsync(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted);
}