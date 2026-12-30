using System;
using System.Data;
using Dapper;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.TypeHandlers
{
    public class UInt32ArrayTypeHandler : SqlMapper.TypeHandler<UInt32[]>
    {
        public override UInt32[] Parse(object value)
        {
            if (value is null)
            {
                return Array.Empty<UInt32>();
            }

            return ArrayConversionUtility.DeserializeUInt32(value.ToString());
        }

        public override void SetValue(IDbDataParameter parameter, UInt32[] value)
        {
            parameter.Value = ArrayConversionUtility.SerializeUInt32(value);
        }
    }
}
