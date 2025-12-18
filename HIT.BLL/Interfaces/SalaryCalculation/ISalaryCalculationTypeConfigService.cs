using HIT.Common.DTOs.SalaryCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.SalaryCalculation
{
    public interface ISalaryCalculationTypeConfigService
    {
        Task<List<SalaryCalculationTypeConfigResponseDTO>> GetByCompanyIdAsync();
        Task<SalaryCalculationTypeConfigResponseDTO> CreateOrUpdateAsync(SalaryCalculationTypeConfigDto dto);
        Task<bool> DeleteAsync(int id);


     //   Task<SalaryCalculationTypeConfigResponseDTO> CreateSalaryCaltuatuinlogic(SalaryCalculationRequestDto dto);



    }
}
