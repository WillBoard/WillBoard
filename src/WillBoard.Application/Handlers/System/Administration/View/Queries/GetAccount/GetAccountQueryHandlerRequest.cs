using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccount
{
    public class GetAccountQueryHandlerRequest : IRequest<Result<GetAccountQueryHandlerResponse, InternalError>>
    {
        public Guid AccountId { get; set; }
    }
}
