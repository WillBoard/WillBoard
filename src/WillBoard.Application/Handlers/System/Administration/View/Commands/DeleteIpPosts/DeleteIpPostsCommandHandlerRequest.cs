using Mediator;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.System.Administration.View.Commands.DeleteIpPosts
{
    public class DeleteIpPostsCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public IpVersion IpVersion { get; set; }
        public string IpNumber { get; set; }
    }
}
