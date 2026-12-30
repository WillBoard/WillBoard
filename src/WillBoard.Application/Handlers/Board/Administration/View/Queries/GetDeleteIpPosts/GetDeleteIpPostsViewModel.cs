using System;
using WillBoard.Core.Enums;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetDeleteIpPosts
{
    public class GetDeleteIpPostsViewModel
    {
        public string BoardId { get; set; }
        public IpVersion IpVersion { get; set; }
        public UInt128 IpNumber { get; set; }
    }
}
