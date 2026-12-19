using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetBans
{
    public class GetBansViewModel
    {
        public IEnumerable<Ban> BanCollection { get; set; }
        public int Page { get; set; }
        public int PageMax { get; set; }
    }
}
