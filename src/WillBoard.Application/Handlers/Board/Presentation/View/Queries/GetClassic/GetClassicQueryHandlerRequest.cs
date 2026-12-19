using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetClassic
{
    public class GetClassicQueryHandlerRequest : IRequest<Result<GetClassicQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int Page { get; set; }
    }
}
