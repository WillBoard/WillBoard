using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteBan
{
    public class GetDeleteBanQueryHandlerRequest : IRequest<Result<GetDeleteBanQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public Guid BanId { get; set; }
    }
}
