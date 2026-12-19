using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetBans
{
    public class GetBansViewModel
    {
        public WillBoard.Core.Entities.Board Board { get; set; }
        public IEnumerable<Ban> BanCollection { get; set; }
        public int Page { get; set; }
        public int PageMax { get; set; }
    }
}
