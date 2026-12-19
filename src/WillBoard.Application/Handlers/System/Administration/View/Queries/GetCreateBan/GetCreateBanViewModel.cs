using System;
using WillBoard.Core.Enums;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetCreateBan
{
    public class GetCreateBanViewModel
    {
        public IpVersion IpVersion { get; set; }
        public UInt128 IpNumber { get; set; }
    }
}
