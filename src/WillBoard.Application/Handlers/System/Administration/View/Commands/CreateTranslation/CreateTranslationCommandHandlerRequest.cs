using Mediator;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.CreateTranslation
{
    public class CreateTranslationCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string Language { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
