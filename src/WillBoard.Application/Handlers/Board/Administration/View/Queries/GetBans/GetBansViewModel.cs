using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetBans
{
    public class GetBansViewModel
    {
        public WillBoard.Core.Entities.Board Board { get; set; }
        public IEnumerable<Ban> BanCollection { get; set; }
        public int PageCurrent { get; set; }
        public int PageTotal { get; set; }
    }
}
