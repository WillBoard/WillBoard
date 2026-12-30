using Mediator;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetIp
{
    public class GetIpQueryHandlerRequest : IRequest<Result<GetIpQueryHandlerResponse, InternalError>>
    {
        public string BoardId { get; set; }
        public IpVersion IpVersion { get; set; }
        public string IpNumber { get; set; }
    }
}
