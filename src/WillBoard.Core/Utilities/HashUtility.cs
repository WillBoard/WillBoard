using System.Text;

namespace WillBoard.Core.Utilities
{
    public static class HashUtility
    {
        public static string Serialize(byte[] hashByteArray)
        {
            StringBuilder stringBuilder = new StringBuilder();

            for (int hi = 0; hi < hashByteArray.Length; hi++)
            {
                stringBuilder.Append(hashByteArray[hi].ToString("x2"));
            }

            return stringBuilder.ToString();
        }
    }
}
