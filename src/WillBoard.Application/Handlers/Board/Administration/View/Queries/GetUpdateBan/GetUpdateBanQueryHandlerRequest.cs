using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetUpdateBan
{
    public class GetUpdateBanQueryHandlerRequest : IRequest<Result<GetUpdateBanQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public Guid BanId { get; set; }
    }
}
