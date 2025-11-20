using HIT.DAL.Models.Forms.FieldMasterModel;
using HIT.DAL.Models.OD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Forms
{
    public interface IFieldMasterRepository
    {
        Task<FieldMaster?> GetFieldMasterByIdAsync(int fieldId, int companyId);
        Task<int> CreateFieldMasterAsync(FieldMaster fieldMaster);
        Task<List<FieldMaster>> GetAllFieldMastersAsync(int companyId);
      
    }
}
