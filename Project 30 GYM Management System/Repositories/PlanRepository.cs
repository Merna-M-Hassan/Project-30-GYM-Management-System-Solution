using Microsoft.EntityFrameworkCore;
using Project_30_GYM_Management_System.Contexts;
using Project_30_GYM_Management_System.Entities;
using Project_30_GYM_Management_System.Repositories.Contract;

namespace Project_30_GYM_Management_System.Repositories
{

    //Data access class: responsible for query formation/creation, and talk to the DB.
    public class PlanRepository : IPlanRepository
    {

        //Object from DbContext to talk to the DB. Or open a connection with DB.
        //Whenever this class needs data, it "calls" the database through dbContext.
        //private GymDbContext dbContext = new GymDbContext();

        private readonly GymDbContext _dbContext;
        //Inject object in run-time from GymDbContext 
        public PlanRepository(GymDbContext dbContext)   //automatically injected.   
        {
           _dbContext = dbContext;    // It holds the DB connection
        }


        //Once user cancel loading for data, the retrieval process must be stopped from the server. -->caleed "CancellationToken"
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct=default)
        {
            // The actual SQL happens here
            var plans = await _dbContext.Plans.AsNoTracking().ToListAsync(ct);

            return plans;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            //search for this id in RAM first, if found it return to RAM. If not send a query to SQL to search and select this Id.
            return await _dbContext.Plans.FindAsync([id], ct);
        }
    }
}
