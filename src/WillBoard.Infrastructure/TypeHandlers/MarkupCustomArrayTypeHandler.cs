using System;
using System.Data;
using Dapper;
using WillBoard.Core.Classes;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.TypeHandlers
{
    public class MarkupCustomArrayTypeHandler : SqlMapper.TypeHandler<MarkupCustom[]>
    {
        public override MarkupCustom[] Parse(object value)
        {
            if (value is null)
            {
                return Array.Empty<MarkupCustom>();
            }

            return ArrayConversionUtility.DeserializeMarkupCustom(value.ToString());
        }

        public override void SetValue(IDbDataParameter parameter, MarkupCustom[] value)
        {
            parameter.Value = ArrayConversionUtility.SerializeMarkupCustom(value);
        }
    }
}
