using System;
using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Commands.CreateBanAppealBoard
{
    public class CreateBanAppealBoardCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string BoardId { get; set; }
        public Guid BanId { get; set; }
        public string Message { get; set; }
    }
}
