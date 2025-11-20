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
        //Task<OTRateSlabMaster> GetOTRateSlabByIdAsync(int id);
        Task<(int Id, string Status)> UpdateOTRateSlabAsync(OTRateSlabMaster slab);

        Task<IEnumerable<OTRateSlabMaster>> GetAllOTRateSlabsAsync();
        Task<OTRateSlabMaster?> GetOTRateSlabByIdAsync(int id);



    }
}
