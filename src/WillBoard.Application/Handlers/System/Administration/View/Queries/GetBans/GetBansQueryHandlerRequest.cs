using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetBans
{
    public class GetBansQueryHandlerRequest : IRequest<Result<GetBansQueryHandlerResponse, InternalError>>
    {
        public int Page { get; set; }
    }
}
