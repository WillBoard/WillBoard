using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetChangeAccountPassword
{
    public class GetChangeAccountPasswordQueryHandlerRequest : IRequest<Result<GetChangeAccountPasswordQueryHandlerResponse, InternalError>>
    {
        public Guid AccountId { get; set; }
    }
}
