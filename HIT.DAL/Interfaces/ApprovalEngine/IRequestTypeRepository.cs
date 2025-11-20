using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApprovalEngine
{
    public interface IRequestTypeRepository
    {
        Task<string?> GetRequestTypeNameByIdAsync(int requestTypeId);
        Task<RequestTypeMaster?> GetByIdAsync(int requestTypeId);
        Task<string?> GetRequestTypeNameByGenericIdAsync(int requestTypeId);
        

        }
}
