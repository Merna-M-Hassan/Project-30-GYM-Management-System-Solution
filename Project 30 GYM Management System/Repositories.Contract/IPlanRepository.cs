using Project_30_GYM_Management_System.Entities;

namespace Project_30_GYM_Management_System.Repositories.Contract
{
    public interface IPlanRepository
    {
        // returns a list of Plans and accepts a CancellationToken
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct=default);

        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
