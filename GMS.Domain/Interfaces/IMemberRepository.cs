using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMS.Domain.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Members>
    {
        Task<Members?> GetByMemberCodeAsync(string memberCode);
        Task<bool> ExistsByMobileAsync(string mobile);
    }
}
