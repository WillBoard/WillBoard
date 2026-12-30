using System;
using System.Data;
using Dapper;
using WillBoard.Core.Classes;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.TypeHandlers
{
    public class BlockListArrayTypeHandler : SqlMapper.TypeHandler<BlockList[]>
    {
        public override BlockList[] Parse(object value)
        {
            if (value is null)
            {
                return Array.Empty<BlockList>();
            }

            return ArrayConversionUtility.DeserializeBlockList(value.ToString());
        }

        public override void SetValue(IDbDataParameter parameter, BlockList[] value)
        {
            parameter.Value = ArrayConversionUtility.SerializeBlockList(value);
        }
    }
}
