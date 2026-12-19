using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.Board.Presentation.View.Queries.GetBans
{
    public class GetBansViewModel
    {
        public IDictionary<WillBoard.Core.Entities.Ban, BanAppeal> BanDictionary { get; set; }
    }
}
