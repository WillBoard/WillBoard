namespace WillBoard.Core.Errors
{
    public class InternalError
    {
        public int Status { get; private set; }
        public string Code { get; private set; }
        public object[] ArgumentArray { get; private set; }

        public InternalError(int status, string code, params object[] argumentArray)
        {
            Status = status;
            Code = code;
            ArgumentArray = argumentArray;
        }
    }
}
