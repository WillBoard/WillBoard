using System;
using WillBoard.Core.Enums;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetCreateBan
{
    public class GetCreateBanViewModel
    {
        public string BoardId { get; set; }
        public IpVersion IpVersion { get; set; }
        public UInt128 IpNumber { get; set; }
    }
}
