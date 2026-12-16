using Project_30_GYM_Management_System.Entities;
using System.Linq.Expressions;

namespace Project_30_GYM_Management_System.Repositories.Contract
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct);
    }
}
