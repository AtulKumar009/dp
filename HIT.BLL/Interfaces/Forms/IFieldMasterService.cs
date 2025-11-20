//using HIT.DAL.Models.Forms.FieldMasterModel;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using HIT.Common.DTOs.Forms.JobApplicationDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Forms
{
    public interface IFieldMasterService
    {
        Task<FieldMasterResponse?> GetFiledMasterByIdAsync(int fieldMasterId);
        
       // Task<List<FieldMasterResponse>> GetAllFieldMasterAsync();
        Task<List<FieldMasterResponse>> GetAllFieldMastersAsync();




        Task<FieldMasterResponse> CreatefieldMasterAsync(FieldMasterRequest request);

    }
}
