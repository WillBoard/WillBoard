using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateAuthorization
{
    public class GetUpdateAuthorizationQueryHandlerRequest : IRequest<Result<GetUpdateAuthorizationQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public Guid AuthorizationId { get; set; }
    }
}
