using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetBanAppeals
{
    public class GetBanAppealsViewModel
    {
        public IEnumerable<BanAppeal> BanAppealCollection { get; set; }
        public int PageCurrent { get; set; }
        public int PageTotal { get; set; }
    }
}
