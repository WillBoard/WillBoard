using System.Collections.Generic;

namespace WillBoard.Application.Handlers.Board.Administration.View.Queries.GetBanAppeals
{
    public class GetBanAppealsViewModel
    {
        public WillBoard.Core.Entities.Board Board { get; set; }
        public IEnumerable<Core.Entities.BanAppeal> BanAppealCollection { get; set; }
        public int PageCurrent { get; set; }
        public int PageTotal { get; set; }
    }
}
