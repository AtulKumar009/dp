using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace HIT.DAL.TypeHandlers
{
    public class JsonTypeHandler<T> : SqlMapper.TypeHandler<T> where T : class, new()
    {
        public override void SetValue(IDbDataParameter parameter, T value)
        {
            parameter.Value = JsonConvert.SerializeObject(value);
        }

        public override T Parse(object value)
        {
            if (value == null || value is DBNull)
                return new T();

            return JsonConvert.DeserializeObject<T>(value.ToString());
        }
    }
}
