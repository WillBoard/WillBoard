using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteTranslation
{
    public class GetDeleteTranslationQueryHandlerRequest : IRequest<Result<GetDeleteTranslationQueryHandlerResponse, InternalError>>
    {
        public string Language { get; set; }
        public string Key { get; set; }
    }
}
