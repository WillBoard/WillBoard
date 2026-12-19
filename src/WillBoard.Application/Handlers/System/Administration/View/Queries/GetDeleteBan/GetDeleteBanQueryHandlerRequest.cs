using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteBan
{
    public class GetDeleteBanQueryHandlerRequest : IRequest<Result<GetDeleteBanQueryHandlerResponse, InternalError>>
    {
        public Guid BanId { get; set; }
    }
}
