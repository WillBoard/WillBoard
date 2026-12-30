using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetUpdateTranslation
{
    public class GetUpdateTranslationQueryHandlerRequest : IRequest<Result<GetUpdateTranslationQueryHandlerResponse, InternalError>>
    {
        public string Language { get; set; }
        public string Key { get; set; }
    }
}
