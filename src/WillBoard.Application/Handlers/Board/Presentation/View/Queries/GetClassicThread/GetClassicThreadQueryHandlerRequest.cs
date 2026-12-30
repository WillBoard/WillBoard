using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetClassicThread
{
    public class GetClassicThreadQueryHandlerRequest : IRequest<Result<GetClassicThreadQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int ThreadId { get; set; }
        public int? Last { get; set; }
    }
}
