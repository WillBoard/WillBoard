using System;
using System.Data;
using Dapper;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.TypeHandlers
{
    public class StringArrayTypeHandler : SqlMapper.TypeHandler<string[]>
    {
        public override string[] Parse(object value)
        {
            if (value is null)
            {
                return Array.Empty<string>();
            }

            return ArrayConversionUtility.DeserializeString(value.ToString());
        }

        public override void SetValue(IDbDataParameter parameter, string[] value)
        {
            parameter.Value = ArrayConversionUtility.SerializeString(value);
        }
    }
}
