using DAL.IRepositories;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class CheckUpFileRepository : Repository<CheckUpFile>, ICheckUpFileRepository
    {
        private readonly DoctorPlatformContext _context;
        public CheckUpFileRepository(DoctorPlatformContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<CheckUpFile> GetCheckUpFilesByCheckUpId(long checkUpId)
        {
            return _context.Set<CheckUpFile>().Where(c => c.CheckUpId == checkUpId).ToList();
        }
    }
}
