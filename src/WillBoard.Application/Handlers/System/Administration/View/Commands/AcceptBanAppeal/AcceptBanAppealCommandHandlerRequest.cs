using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.AcceptBanAppeal
{
    public class AcceptBanAppealCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public Guid BanAppealId { get; set; }
    }
}
