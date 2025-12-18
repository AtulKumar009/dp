using HIT.DAL.Models.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy.Compliance
{
    public interface IOTRateSlabMasterRepository
    {
        Task<int> CreateOTRateSlabAsync(OTRateSlabMaster model);
        Task<(int Id, string Status)> UpdateOTRateSlabAsync(OTRateSlabMaster slab);
        Task<IEnumerable<OTRateSlabMaster>> GetAllOTRateSlabsAsync(int companyId);   // company filter
        Task<OTRateSlabMaster?> GetOTRateSlabByIdAsync(int id, int companyId);      // company filter
    }
}
