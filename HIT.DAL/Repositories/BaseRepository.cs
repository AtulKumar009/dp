using HIT.DAL.db;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories
{
    public abstract class BaseRepository
    {
        protected IDbConnection CreateConnection()
        {
            return DbContextHelper.GetConnection();
        }
    }
}
