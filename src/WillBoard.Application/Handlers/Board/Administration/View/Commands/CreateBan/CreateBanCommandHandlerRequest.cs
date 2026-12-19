using System;
using Mediator;
using WillBoard.Core.Enums;
using WillBoard.Core.Errors;
using WillBoard.Core.Results;

namespace WillBoard.Application.Handlers.Board.Administration.View.Commands.CreateBan
{
    public class CreateBanCommandHandlerRequest : IRequest<Status<InternalError>>
    {
        public string BoardId { get; set; }
        public IpVersion IpVersion { get; set; }
        public string IpNumber { get; set; }
        public byte Cidr { get; set; }
        public string ExclusionIpNumberCollection { get; set; }
        public DateTime? Expiration { get; set; }
        public bool Appeal { get; set; }
        public string Reason { get; set; }
        public string Note { get; set; }
    }
}
