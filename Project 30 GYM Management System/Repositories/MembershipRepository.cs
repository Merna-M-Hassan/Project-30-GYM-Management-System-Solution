using Microsoft.EntityFrameworkCore;
using Project_30_GYM_Management_System.Contexts;
using Project_30_GYM_Management_System.Entities;
using Project_30_GYM_Management_System.Repositories.Contract;
using System.Linq.Expressions;

namespace Project_30_GYM_Management_System.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }
    }
}
