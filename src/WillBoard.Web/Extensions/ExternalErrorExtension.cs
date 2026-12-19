using System;
using WillBoard.Core.Errors;
using WillBoard.Core.Exceptions;

namespace WillBoard.Web.Extensions
{
    public static class ExternalErrorExtension
    {
        public static ExternalError ToExternalError(this Exception exception)
        {
            if (exception is ErrorException errorException && exception.GetType() == typeof(ErrorException))
            {
                return new ExternalError(errorException.Status, errorException.Code, errorException.Message);
            }

            return new ExternalError(500, "InternalServerError", "Internal server error");
        }
    }
}
