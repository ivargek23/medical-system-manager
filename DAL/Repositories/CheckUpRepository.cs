using DAL.IRepositories;
using DAL.Models;

namespace DAL.Repositories
{
    public class CheckUpRepository : Repository<CheckUp>, ICheckUpRepository
    {
        public CheckUpRepository(DoctorPlatformContext context) : base(context)
        {
        }
    }
}