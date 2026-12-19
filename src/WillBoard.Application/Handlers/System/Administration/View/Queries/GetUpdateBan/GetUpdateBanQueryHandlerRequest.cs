using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateBan
{
    public class GetUpdateBanQueryHandlerRequest : IRequest<Result<GetUpdateBanQueryHandlerResponse, InternalError>>
    {
        public Guid BanId { get; set; }
    }
}
