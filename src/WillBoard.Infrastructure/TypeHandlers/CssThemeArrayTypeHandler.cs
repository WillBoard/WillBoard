using System;
using System.Data;
using Dapper;
using WillBoard.Core.Classes;
using WillBoard.Core.Utilities;

namespace WillBoard.Infrastructure.TypeHandlers
{
    public class CssThemeArrayTypeHandler : SqlMapper.TypeHandler<CssTheme[]>
    {
        public override CssTheme[] Parse(object value)
        {
            if (value is null)
            {
                return Array.Empty<CssTheme>();
            }

            return ArrayConversionUtility.DeserializeCssTheme(value.ToString());
        }

        public override void SetValue(IDbDataParameter parameter, CssTheme[] value)
        {
            parameter.Value = ArrayConversionUtility.SerializeCssTheme(value);
        }
    }
}
