using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetTranslations
{
    public class GetTranslationsQueryHandlerRequest : IRequest<Result<GetTranslationsQueryHandlerResponse, InternalError>>
    {
    }
}
