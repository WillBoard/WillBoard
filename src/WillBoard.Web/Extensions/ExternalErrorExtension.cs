using System;
using WillBoard.Core.Errors;
using WillBoard.Core.Exceptions;

namespace WillBoard.Web.Extensions
{
    public static class ExternalErrorExtension
    {
        public static ExternalError ToExternalError(this Exception exception)
        {
            var errorException = exception as ErrorException;
            if (errorException is null)
            {
                return new ExternalError(500, "InternalServerError", "Internal server error");
            }

            return new ExternalError(errorException.Status, errorException.Code, errorException.Message);
        }
    }
}
