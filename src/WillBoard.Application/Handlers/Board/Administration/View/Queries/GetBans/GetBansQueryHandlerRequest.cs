using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetBans
{
    public class GetBansQueryHandlerRequest : IRequest<Result<GetBansQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int Page { get; set; }
    }
}
