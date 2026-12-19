using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetReports
{
    public class GetReportsQueryHandlerRequest : IRequest<Result<GetReportsQueryHandlerResponse, InternalError>>
    {
        public int Page { get; set; }
    }
}
