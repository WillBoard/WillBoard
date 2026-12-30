using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetCatalog
{
    public class GetCatalogQueryHandlerRequest : IRequest<Result<GetCatalogQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
    }
}
