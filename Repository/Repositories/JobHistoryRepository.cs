using Domain.Entities;
using Repository.Data;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories
{
    public class JobHistoryRepository : BaseRepository<JobHistory>, IJobHistoryRepository
    {
        public JobHistoryRepository(AppDbContext context) : base(context)
        {
        }
    }
}
