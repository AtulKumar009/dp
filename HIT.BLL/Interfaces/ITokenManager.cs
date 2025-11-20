using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Models;

namespace HIT.BLL.Interfaces
{
    public interface ITokenManager
    {
        Task<RefreshToken> GenerateAndSaveRefreshToken(int userId);
    }
}
