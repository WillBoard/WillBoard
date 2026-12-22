using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetBans
{
    public class GetBansViewModel
    {
        public IEnumerable<Ban> BanCollection { get; set; }
        public int PageCurrent { get; set; }
        public int PageTotal { get; set; }
    }
}
