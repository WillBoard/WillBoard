using System.Collections.Generic;
using WillBoard.Core.Entities;

namespace WillBoard.Application.Handlers.System.Administration.View.Queries.GetAccountAuthentications
{
    public class GetAccountAuthenticationsViewModel
    {
        public WillBoard.Core.Entities.Account Account { get; set; }
        public IEnumerable<Authentication> AuthenticationCollection { get; set; }
        public int Page { get; set; }
        public int PageMax { get; set; }
    }
}
