using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteAuthorization
{
    public class GetDeleteAuthorizationQueryHandlerRequest : IRequest<Result<GetDeleteAuthorizationQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public Guid AuthorizationId { get; set; }
    }
}
