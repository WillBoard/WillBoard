using System;
using System.Data;
using Dapper;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.TypeHandlers
{
    public class UInt128ArrayTypeHandler : SqlMapper.TypeHandler<UInt128[]>
    {
        public override UInt128[] Parse(object value)
        {
            if (value is null)
            {
                return Array.Empty<UInt128>();
            }

            return ArrayConversionUtility.DeserializeUInt128(value.ToString());
        }

        public override void SetValue(IDbDataParameter parameter, UInt128[] value)
        {
            parameter.Value = ArrayConversionUtility.SerializeUInt128(value);
        }
    }
}
