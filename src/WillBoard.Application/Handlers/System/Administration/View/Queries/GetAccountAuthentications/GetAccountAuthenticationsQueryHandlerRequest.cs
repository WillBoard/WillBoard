using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccountAuthentications
{
    public class GetAccountAuthenticationsQueryHandlerRequest : IRequest<Result<GetAccountAuthenticationsQueryHandlerResponse, InternalError>>
    {
        public Guid AccountId { get; set; }
        public int Page { get; set; }
    }
}
