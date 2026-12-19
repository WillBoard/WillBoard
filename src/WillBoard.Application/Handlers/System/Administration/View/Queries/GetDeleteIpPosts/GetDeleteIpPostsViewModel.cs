using System;
using WillBoard.Core.Enums;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetDeleteIpPosts
{
    public class GetDeleteIpPostsViewModel
    {
        public IpVersion IpVersion { get; set; }
        public UInt128 IpNumber { get; set; }
    }
}
