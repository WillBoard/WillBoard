using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetCreateReport
{
    public class GetCreateReportQueryHandlerRequest : IRequest<Result<GetCreateReportQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public int PostId { get; set; }
    }
}
