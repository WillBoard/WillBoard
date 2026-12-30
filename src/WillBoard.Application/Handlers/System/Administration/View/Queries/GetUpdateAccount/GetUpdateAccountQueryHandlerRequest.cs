using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateAccount
{
    public class GetUpdateAccountQueryHandlerRequest : IRequest<Result<GetUpdateAccountQueryHandlerResponse, InternalError>>
    {
        public Guid AccountId { get; set; }
    }
}
