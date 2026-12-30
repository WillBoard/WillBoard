namespace WillBoard.Web.Extensions
{
    public static class StringExtension
    {
        public static int? ToNullableInt(this string value)
        {
            if (int.TryParse(value, out int result) == true)
            {
                return result;
            }

            return null;
        }
    }
}
