using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteBan
{
    public class DeleteBanCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public Guid BanId { get; set; }
    }
}
