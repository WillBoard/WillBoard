using System;
using System.Collections.Generic;
using WillBoard.Core.Entities;
using WillBoard.Core.Enums;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetIp
{
    public class GetIpViewModel
    {
        public IEnumerable<Post> PostCollection { get; set; }
        public IpVersion IpVersion { get; set; }
        public UInt128 IpNumber { get; set; }
        public string Dns { get; set; }
        public string Country { get; set; }
    }
}
