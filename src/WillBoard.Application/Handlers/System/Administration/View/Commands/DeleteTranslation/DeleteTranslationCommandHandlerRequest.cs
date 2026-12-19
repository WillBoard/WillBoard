using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteTranslation
{
    public class DeleteTranslationCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string Language { get; set; }
        public string Key { get; set; }
    }
}
