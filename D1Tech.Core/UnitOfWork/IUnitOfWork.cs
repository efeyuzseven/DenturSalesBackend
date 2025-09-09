using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D1Tech.Core.UnitOfWork
{
    public interface IUnitOfWork
    {
        Task CommitAsync();

        void Commit();

        Task BeginTransactionAsync();

        Task CommitTransactionAsync();

        Task RollbackAsync();
    }
}
